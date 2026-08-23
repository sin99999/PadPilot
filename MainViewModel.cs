using System.Windows.Input;
using PadPilot.Core;

namespace PadPilot;

public sealed class MainViewModel
{
    public const string StatusStopped = "停止中";
    public const string StatusRunning = "稼働中";
    public const string StatusNoPad = "コントローラーがつながっていません";
    public const string HintIdle = "コントローラーの入力欄をクリックして、キーを割り当てます。空にするときは右クリックです。";
    public const string HintListening = "キーを押すか、下の特殊な割り当てを選んでください。空にするときは右クリックです。";

    private readonly MapperService _mapper;
    private readonly MappingStore _store;
    private readonly LanguageStore _languages;
    private readonly Action<Action> _onUi;
    private readonly List<ushort> _listenModifiers = new();
    private MappingTable _table;
    private bool _padConnected = true;

    public MainViewModel(MapperService mapper, MappingStore store, Action<Action> onUi, LanguageStore? languages = null)
    {
        _mapper = mapper;
        _store = store;
        _languages = languages ?? LanguageStore.Memory();
        _onUi = onUi;
        Language = _languages.Load();
        HintText = Text.HintIdle;
        StatusText = Text.StatusStopped;
        _table = _store.Load();
        StartCommand = new RelayCommand(Start, () => !IsRunning);
        StopCommand = new RelayCommand(Stop, () => IsRunning);
        _mapper.ConnectionChanged += connected => _onUi(() =>
        {
            _padConnected = connected;
            RefreshStatus();
        });
        RefreshStatus();
    }

    public event Action? UiChanged;

    public RelayCommand StartCommand { get; }

    public RelayCommand StopCommand { get; }

    public bool IsRunning { get; private set; }

    public PadButton? Listening { get; private set; }

    public bool ShowSpecialPanel => Listening is not null && !IsRunning;

    public UiLanguage Language { get; private set; }

    public UiStrings Text => UiStrings.For(Language);

    public string StatusText { get; private set; } = StatusStopped;

    public string HintText { get; private set; } = HintIdle;

    public bool CanEdit => !IsRunning;

    public void BeginListen(PadButton button)
    {
        if (IsRunning)
        {
            return;
        }

        Listening = button;
        _listenModifiers.Clear();
        HintText = Text.HintListening;
        RaiseUi();
    }

    public void SetLanguage(UiLanguage language)
    {
        if (Language == language)
        {
            return;
        }

        Language = language;
        _languages.Save(language);
        HintText = Listening is null ? Text.HintIdle : Text.HintListening;
        RefreshStatus();
        RaiseUi();
    }

    public void HandleListenKeyDown(ushort virtualKey)
    {
        if (Listening is null)
        {
            return;
        }

        if (KeyChord.IsModifier(virtualKey))
        {
            if (!_listenModifiers.Contains(virtualKey))
            {
                _listenModifiers.Add(virtualKey);
                RaiseUi();
            }

            return;
        }

        Commit(BoundAction.FromKeyboard(new KeyChord(_listenModifiers.Concat(new[] { virtualKey }))));
    }

    public void HandleListenKeyUp(ushort virtualKey)
    {
        if (Listening is null || !KeyChord.IsModifier(virtualKey))
        {
            return;
        }

        if (!_listenModifiers.Remove(virtualKey))
        {
            return;
        }

        if (_listenModifiers.Count == 0)
        {
            Commit(BoundAction.FromKeyboard(new KeyChord(virtualKey)));
            return;
        }

        RaiseUi();
    }

    public void ApplyListenKey(Key key)
    {
        Key actual = key == Key.System ? Key.System : key;
        if (actual is Key.None or Key.DeadCharProcessed or Key.ImeProcessed)
        {
            return;
        }

        int virtualKey = KeyInterop.VirtualKeyFromKey(actual);
        if (virtualKey <= 0)
        {
            return;
        }

        HandleListenKeyDown((ushort)virtualKey);
    }

    public void AssignSpecial(SpecialAction special)
    {
        if (Listening is not { } button)
        {
            return;
        }

        BoundAction action = BoundAction.FromSpecial(special);
        foreach (PadButton related in PadGroups.RelatedFor(special, button))
        {
            _table.Set(related, action);
        }

        FinishListen();
        _store.Save(_table);
        RaiseUi();
    }

    public void ClearAssignment(PadButton button)
    {
        if (IsRunning)
        {
            return;
        }

        if (_table.TryGet(button, out BoundAction existing))
        {
            foreach (PadButton related in PadGroups.RelatedClear(existing, button))
            {
                _table.Remove(related);
            }
        }
        else
        {
            _table.Remove(button);
        }

        _store.Save(_table);
        if (Listening == button)
        {
            FinishListen();
        }

        RaiseUi();
    }

    public string GetFieldText(PadButton button)
    {
        if (Listening == button)
        {
            if (_listenModifiers.Count == 0)
            {
                return "…";
            }

            return KeyDisplay.FromChord(new KeyChord(_listenModifiers)) + "+…";
        }

        if (_table.TryGet(button, out BoundAction action))
        {
            return action.ToFieldText(Language);
        }

        return "—";
    }

    public string? GetFieldToolTip(PadButton button)
    {
        if (Listening == button || !_table.TryGet(button, out BoundAction action))
        {
            return null;
        }

        return action.ToToolTip(Language);
    }

    public void Shutdown() => Stop();

    internal MappingTable TableForTest => _table;

    private void Commit(BoundAction action)
    {
        if (Listening is not { } button)
        {
            return;
        }

        _table.Set(button, action);
        _store.Save(_table);
        FinishListen();
        RaiseUi();
    }

    private void FinishListen()
    {
        Listening = null;
        _listenModifiers.Clear();
        HintText = Text.HintIdle;
    }

    private void Start()
    {
        if (IsRunning)
        {
            return;
        }

        FinishListen();
        _padConnected = true;
        IsRunning = true;
        _mapper.Start(_table);
        RefreshStatus();
        StartCommand.RaiseCanExecuteChanged();
        StopCommand.RaiseCanExecuteChanged();
        RaiseUi();
    }

    private void Stop()
    {
        _mapper.Stop();
        IsRunning = false;
        _padConnected = true;
        RefreshStatus();
        StartCommand.RaiseCanExecuteChanged();
        StopCommand.RaiseCanExecuteChanged();
        RaiseUi();
    }

    private void RefreshStatus()
    {
        if (!IsRunning)
        {
            StatusText = Text.StatusStopped;
            return;
        }

        StatusText = _padConnected ? Text.StatusRunning : Text.StatusNoPad;
    }

    private void RaiseUi() => UiChanged?.Invoke();
}
