using System.Windows;
using System.Windows.Threading;
using PadPilot.Core;
using PadPilot.Input;

namespace PadPilot;

public partial class App : Application
{
    private Mutex? _mutex;
    private MapperService? _mapper;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var languages = new LanguageStore();
        UiStrings startupText = UiStrings.For(languages.Load());

        _mutex = new Mutex(true, @"Local\PadPilot.SingleInstance", out bool created);
        if (!created)
        {
            MessageBox.Show(
                startupText.AlreadyRunning,
                "PadPilot",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
            Shutdown();
            return;
        }

        var mapper = new MapperService(new XInputReader(), new KeySender());
        _mapper = mapper;
        var store = new MappingStore();
        var viewModel = new MainViewModel(mapper, store, action =>
        {
            Dispatcher dispatcher = Current.Dispatcher;
            if (dispatcher.CheckAccess())
            {
                action();
            }
            else
            {
                dispatcher.Invoke(action);
            }
        }, languages);

        var window = new MainWindow(viewModel);
        MainWindow = window;
        window.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _mapper?.Dispose();
        if (_mutex is not null)
        {
            try
            {
                _mutex.ReleaseMutex();
            }
            catch (ApplicationException)
            {
            }

            _mutex.Dispose();
        }

        base.OnExit(e);
    }
}
