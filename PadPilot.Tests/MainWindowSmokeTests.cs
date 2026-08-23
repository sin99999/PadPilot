using System.IO;
using System.Windows;
using System.Windows.Input;
using PadPilot.Core;

namespace PadPilot.Tests;

public sealed class MainWindowSmokeTests
{
    [Fact]
    public void Window_AssignStartStop_UpdatesFields()
    {
        Exception? error = null;
        var thread = new Thread(() =>
        {
            try
            {
                string path = Path.Combine(Path.GetTempPath(), "PadPilotTests", Guid.NewGuid().ToString("N"), "mapping.json");
                var mapper = new MapperService(new IdlePad(), new SilentSender());
                var vm = new MainViewModel(mapper, new MappingStore(path), action => action());
                var window = new MainWindow(vm);
                window.Show();
                Assert.NotNull(window.FieldHome);
                window.FieldA.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Button.ClickEvent));
                Assert.Equal("…", window.FieldA.Content);
                Assert.Equal(Visibility.Visible, window.SpecialPanel.Visibility);
                vm.ApplyListenKey(Key.Space);
                window.UpdateLayout();
                Assert.Equal("Space", window.FieldA.Content);
                Assert.Equal(Visibility.Collapsed, window.SpecialPanel.Visibility);

                vm.StartCommand.Execute(null);
                Assert.False(window.FieldA.IsEnabled);
                Assert.Equal(MainViewModel.StatusRunning, window.StatusText.Text);

                vm.StopCommand.Execute(null);
                Assert.True(window.FieldA.IsEnabled);
                Assert.Equal(MainViewModel.StatusStopped, window.StatusText.Text);

                window.LanguageBox.SelectedIndex = 1;
                window.UpdateLayout();
                Assert.Equal(UiStrings.English.Start, window.StartButton.Content);
                Assert.Equal(UiStrings.English.StatusStopped, window.StatusText.Text);
                window.Close();
            }
            catch (Exception ex)
            {
                error = ex;
            }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();
        if (error is not null)
        {
            throw error;
        }
    }
}
