using Moonlight_Optimize.DialogBoxes;
using Moonlight_Optimize.Tools;
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Moonlight_Optimize
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private void PlayButtonSound(object sender, RoutedEventArgs e)
        {
            if (AppState.SettingsSoundMode)
            {
                using (var soundPlayer = new PlayButtonSound(@"Sound\Click.wav"))
                {
                    soundPlayer.Play();
                }
            }
        }
        private void ButtonAnimation(Button button)
        {
            var scaleAnimation = new DoubleAnimation
            {
                To = 0.91,
                Duration = TimeSpan.FromMilliseconds(100),
                AutoReverse = true
            };

            if (button.RenderTransform is not ScaleTransform scaleTransform)
            {
                scaleTransform = new ScaleTransform(1, 1);
                button.RenderTransform = scaleTransform;
                button.RenderTransformOrigin = new Point(0.5, 0.5);
            }

            scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, scaleAnimation);
            scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, scaleAnimation);
        }
        private void LoadSettings()
        {
            string path = @"Saves\Settings.json";

            if (!File.Exists(path))
            {
                new ErrorDialog("Файл сохранения \"Settings.json\" не был обнаружен").ShowDialog();
                return;
            }

            try
            {
                string json = File.ReadAllText(path);
                var settings = JsonSerializer.Deserialize<AppSettings>(json);

                if (settings != null)
                {
                    AppState.LoadFrom(settings);
                }
            }

            catch (Exception ex)
            {
                new ErrorDialog($"Непредвиденная ошибка во время загрузки: {ex.Message}").ShowDialog();
            }
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && Current.MainWindow is MainWindow mainWindow)
            {
                if (button != mainWindow.Button_Menu_Flip 
                    && button != mainWindow.Button_Main_Menu_Swipe
                    && button != mainWindow.Button_Settings_Menu_Swipe
                    && button != mainWindow.Button_Custom_Menu_Swipe
                    && button != mainWindow.Button_Network_Menu_Swipe
                    && button != mainWindow.Button_Plugins_Menu_Swipe)
                {
                    ButtonAnimation(button);
                }
            }
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            Process currentProcess = Process.GetCurrentProcess();

            Process[] processes = Process.GetProcessesByName(currentProcess.ProcessName);

            if (processes.Length > 1)
            {
                new ErrorDialog("Программа уже запущена.").ShowDialog();

                Shutdown();
                return;
            }

            LoadSettings();
            base.OnStartup(e);
        }
    }
}
