using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using PadPilot.Core;
using PadPilot.Input;

namespace PadPilot;

public partial class MainWindow : Window
{
    private static readonly Brush FieldBrush = new SolidColorBrush(Color.FromRgb(255, 255, 255));
    private static readonly Brush ListenBrush = new SolidColorBrush(Color.FromRgb(255, 241, 198));

    private readonly MainViewModel _viewModel;
    private readonly List<(Button Field, PadButton Button)> _fields = new();
    private readonly List<(Button Button, SpecialAction Action)> _specials = new();
    private ListenKeyboardHook? _listenHook;
    private bool _applyingUi;
    private bool _ready;

    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        DataContext = _viewModel;
        CollectFields();
        CollectSpecials();
        _viewModel.UiChanged += OnUiChanged;
        Closed += (_, _) =>
        {
            _viewModel.UiChanged -= OnUiChanged;
            StopListenHook();
            _viewModel.Shutdown();
        };
        RefreshFields();
        _ready = true;
    }

    private void CollectFields()
    {
        _fields.AddRange(new (Button, PadButton)[]
        {
            (FieldLT, PadButton.LeftTrigger),
            (FieldRT, PadButton.RightTrigger),
            (FieldLB, PadButton.LeftShoulder),
            (FieldRB, PadButton.RightShoulder),
            (FieldView, PadButton.View),
            (FieldMenu, PadButton.Menu),
            (FieldY, PadButton.Y),
            (FieldX, PadButton.X),
            (FieldB, PadButton.B),
            (FieldA, PadButton.A),
            (FieldLsUp, PadButton.LeftStickUp),
            (FieldLsLeft, PadButton.LeftStickLeft),
            (FieldLsRight, PadButton.LeftStickRight),
            (FieldLsDown, PadButton.LeftStickDown),
            (FieldLsClick, PadButton.LeftStickClick),
            (FieldRsUp, PadButton.RightStickUp),
            (FieldRsLeft, PadButton.RightStickLeft),
            (FieldRsRight, PadButton.RightStickRight),
            (FieldRsDown, PadButton.RightStickDown),
            (FieldRsClick, PadButton.RightStickClick),
            (FieldDUp, PadButton.DPadUp),
            (FieldDLeft, PadButton.DPadLeft),
            (FieldDRight, PadButton.DPadRight),
            (FieldDDown, PadButton.DPadDown),
            (FieldHome, PadButton.Home)
        });
    }

    private void CollectSpecials()
    {
        _specials.AddRange(new (Button, SpecialAction)[]
        {
            (SpecialMouseLeft, SpecialAction.MouseLeft),
            (SpecialMouseRight, SpecialAction.MouseRight),
            (SpecialMouseMiddle, SpecialAction.MouseMiddle),
            (SpecialMouseWheelUp, SpecialAction.MouseWheelUp),
            (SpecialMouseWheelDown, SpecialAction.MouseWheelDown),
            (SpecialMouseMove, SpecialAction.MouseMoveAnalog),
            (SpecialMouseWheel, SpecialAction.MouseWheelAnalog)
        });
    }

    private void OnLanguageChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!_ready || _applyingUi || LanguageBox.SelectedItem is not ComboBoxItem item || item.Tag is not string tag)
        {
            return;
        }

        _viewModel.SetLanguage(UiLanguages.Parse(tag));
        RefreshFields();
    }

    private void OnAssignClick(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Tag is string tag && Enum.TryParse(tag, out PadButton padButton))
        {
            _viewModel.BeginListen(padButton);
            RefreshFields();
        }
    }

    private void OnSpecialClick(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && SpecialActions.TryParse(button.Tag as string, out SpecialAction special))
        {
            _viewModel.AssignSpecial(special);
            RefreshFields();
        }
    }

    private void OnAssignRightClick(object sender, MouseButtonEventArgs e)
    {
        if (sender is Button button && button.Tag is string tag && Enum.TryParse(tag, out PadButton padButton))
        {
            e.Handled = true;
            _viewModel.ClearAssignment(padButton);
            RefreshFields();
        }
    }

    private void OnPreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (_viewModel.Listening is null || _listenHook is not null)
        {
            return;
        }

        e.Handled = true;
        Key key = e.Key == Key.System ? e.SystemKey : e.Key;
        int virtualKey = KeyInterop.VirtualKeyFromKey(key);
        if (virtualKey > 0)
        {
            _viewModel.HandleListenKeyDown((ushort)virtualKey);
            RefreshFields();
        }
    }

    private void OnPreviewKeyUp(object sender, KeyEventArgs e)
    {
        if (_viewModel.Listening is null || _listenHook is not null)
        {
            return;
        }

        e.Handled = true;
        Key key = e.Key == Key.System ? e.SystemKey : e.Key;
        int virtualKey = KeyInterop.VirtualKeyFromKey(key);
        if (virtualKey > 0)
        {
            _viewModel.HandleListenKeyUp((ushort)virtualKey);
            RefreshFields();
        }
    }

    private void OnUiChanged()
    {
        if (!Dispatcher.CheckAccess())
        {
            Dispatcher.Invoke(RefreshFields);
            return;
        }

        RefreshFields();
    }

    private void RefreshFields()
    {
        ApplyLanguageChrome();
        foreach ((Button field, PadButton button) in _fields)
        {
            string text = _viewModel.GetFieldText(button);
            field.Content = text;
            field.ToolTip = _viewModel.GetFieldToolTip(button) ?? (text == "—" || text == "…" ? null : text);
            field.Background = _viewModel.Listening == button ? ListenBrush : FieldBrush;
            field.IsEnabled = _viewModel.CanEdit;
        }

        HintText.Text = _viewModel.HintText;
        SpecialPanel.Visibility = _viewModel.ShowSpecialPanel ? Visibility.Visible : Visibility.Collapsed;
        StatusText.Text = _viewModel.StatusText;
        AutomationProperties.SetName(StatusText, _viewModel.StatusText);
        SyncListenHook();
    }

    private void ApplyLanguageChrome()
    {
        UiStrings text = _viewModel.Text;
        _applyingUi = true;
        try
        {
            StartButton.Content = text.Start;
            AutomationProperties.SetName(StartButton, text.Start);
            StopButton.Content = text.Stop;
            AutomationProperties.SetName(StopButton, text.Stop);
            LanguageLabel.Text = text.Language;
            AutomationProperties.SetName(LanguageBox, text.Language);
            StatusLabel.Text = text.StatusLabel;
            SpecialCaption.Text = text.SpecialCaption;
            TitleLeftStick.Text = text.LeftStick;
            TitleRightStick.Text = text.RightStick;
            TitleDPad.Text = text.DPad;
            TitleButtons.Text = text.Buttons;
            LabelLsPress.Text = text.Press;
            LabelRsPress.Text = text.Press;
            PadDpadMark.Text = text.PadDpad;
            AutomationProperties.SetName(FieldHome, text.AssignHome);
            AutomationProperties.SetName(FieldA, text.AssignA);
            if (FieldHome.Template.FindName("HomeCaption", FieldHome) is TextBlock homeCaption)
            {
                homeCaption.Text = text.Home;
            }

            foreach ((Button button, SpecialAction action) in _specials)
            {
                string caption = SpecialActions.ToDisplay(action, _viewModel.Language);
                button.Content = caption;
                AutomationProperties.SetName(button, caption);
            }

            LanguageBox.SelectedIndex = _viewModel.Language == UiLanguage.English ? 1 : 0;
        }
        finally
        {
            _applyingUi = false;
        }
    }

    private void SyncListenHook()
    {
        if (_viewModel.Listening is not null)
        {
            if (_listenHook is not null)
            {
                return;
            }

            var hook = new ListenKeyboardHook();
            hook.KeyDown += virtualKey => Dispatcher.BeginInvoke(() =>
            {
                _viewModel.HandleListenKeyDown(virtualKey);
                RefreshFields();
            });
            hook.KeyUp += virtualKey => Dispatcher.BeginInvoke(() =>
            {
                _viewModel.HandleListenKeyUp(virtualKey);
                RefreshFields();
            });
            if (hook.Start())
            {
                _listenHook = hook;
            }
            else
            {
                hook.Dispose();
            }
        }
        else
        {
            StopListenHook();
        }
    }

    private void StopListenHook()
    {
        _listenHook?.Dispose();
        _listenHook = null;
    }
}
