using Moonlight_Optimize.DialogBoxes;
using Moonlight_Optimize.Tools;
using System.Configuration;
using System.Data;
using System.Text.Json;
using System.Windows;
using System.IO;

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
        protected override void OnStartup(StartupEventArgs e)
        {
            LoadSettings();

            base.OnStartup(e);
        }
    }
}
