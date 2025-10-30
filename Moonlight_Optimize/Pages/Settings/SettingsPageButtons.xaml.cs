using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Text.Json;
using System.IO;
using Moonlight_Optimize.DialogBoxes;
using System.Diagnostics;

namespace Moonlight_Optimize.Pages.Settings
{
    /// <summary>
    /// Логика взаимодействия для SettingsPageButtons.xaml
    /// </summary>
    public partial class SettingsPageButtons : Page
    {
        public SettingsPageButtons()
        {
            InitializeComponent();
        }

        private void ExportProfileButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string path = @"C:\Users\Stase\source\repos\Moonlight_Optimize\Moonlight_Optimize\Saves";
                Process.Start("explorer.exe", path);
            }

            catch (Exception ex)
            {
                new ErrorDialog($"Произошла нрепредвиденная ошибка: {ex.Message}").ShowDialog();
                return;
            }
        }

        private void TranslateButton_Click(object sender, RoutedEventArgs e)
        {

        }

        private void SettingsClaimButton_Click(object sender, RoutedEventArgs e)
        {
            SaveData();
        }

        private void SaveData()
        {
            string path = @"Saves\Settings.json";

            if (!File.Exists(path))
            {
                new ErrorDialog("Файл сохранения \"Settings.json\" не был обнаружен").ShowDialog();
                return;
            }

            try
            {
                var settings = AppState.ToSerializable();
                string json = JsonSerializer.Serialize(settings, new JsonSerializerOptions
                {
                    WriteIndented = true,
                });


                File.WriteAllText(path, json);
                new InfoDialog("Успешно! Данные записаны в \"Settings.json\"").ShowDialog();
            }

            catch (Exception ex)
            {
                new ErrorDialog($"Непредвиденная ошибка во время сохранения: {ex.Message}").ShowDialog();
            }
        }

        private void SettingsUnclaimButton_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
