using Moonlight_Optimize.DialogBoxes;
using Moonlight_Optimize.Games;
using Moonlight_Optimize.Tools;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.IO;
using System.Text.Json;

namespace Moonlight_Optimize.Pages
{
    /// <summary>
    /// Логика взаимодействия для SettingsPage.xaml
    /// </summary>
    public partial class SettingsPage : Page
    {
        public SettingsPage()
        {
            InitializeComponent();
            LoadSettings();
            ApplyStates();

            DropdownListVideoCard.ItemsSource = new List<string>
            {
                "NVIDIA"
            };

            DropdownListOptimizationLvl.ItemsSource = new List<string>
            {
                "ВЫСОКИЙ",
                "СРЕДНИЙ",
                "НИЗКИЙ"
            };

            DropdownListReset.ItemsSource = new List<string>
            {
                "КОНФИГ",
                "ПАРАМЕТР..",
                "КАСТОМ",
                "ВСЕ"
            };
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

        private void ApplyStates()
        {
            SetSwitchState(SwitchSmartModeBorder, LabelSmartMode, AppState.SettingsSmartMode);
            SetSwitchState(SwitchFPSModeBorder, LabelFPSMode, AppState.SettingsFPSMode);
            SetSwitchState(SwitchBestGraphBorder, LabelBestGraph, AppState.SettingsBestGraphMode);
            SetSwitchState(SwitchShadowBorder, LabelShadow, AppState.SettingsShadow);
            SetSwitchState(SwitchGrassBorder, LabelGrass, AppState.SettingsGrass);
            SetSwitchState(SwitchParticlesBorder, LabelParticles, AppState.SettingsPartickles);

            
            switch (AppState.OptimizeLevel)
            {
                case OptimizeLevel.High:
                    DropdownButtonOptimizationLvl.Content = "ВЫСОКИЙ";
                    break;
                case OptimizeLevel.Medium:
                    DropdownButtonOptimizationLvl.Content = "СРЕДНИЙ";
                    break;
                case OptimizeLevel.Low:
                    DropdownButtonOptimizationLvl.Content = "НИЗКИЙ";
                    break;
            }

            switch (AppState.ResetVariable)
            {
                case Settings.SettingsResetVariable.Config:
                    DropdownButtonReset.Content = "КОНФИГ";
                    break;
                case Settings.SettingsResetVariable.Options:
                    DropdownButtonReset.Content = "ПАРАМЕТР..";
                    break;
                case Settings.SettingsResetVariable.Custom:
                    DropdownButtonReset.Content = "КАСТОМ";
                    break;
                case Settings.SettingsResetVariable.All:
                    DropdownButtonReset.Content = "ВСЕ";
                    break;
            }
        }

        private void SetSwitchState(Border border, Label label, bool isOn)
        {
            if (isOn)
            {
                border.Margin = new Thickness(15, 0, 0, 0);
                border.Opacity = 1;
                label.Opacity = 1;
            }
            else
            {
                border.Margin = new Thickness(0, 0, 15, 0);
                border.Opacity = 0.7;
                label.Opacity = 0.5;
            }
        }

        private void SwitchAnimation(Border border, Label label, bool isOn)
        {
            if (isOn)
            {
                ThicknessAnimation marginAnimation = new ThicknessAnimation
                {
                    To = new Thickness(15, 0, 0, 0),
                    Duration = TimeSpan.FromSeconds(0.3),
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
                };

                DoubleAnimation opacityAnimation = new DoubleAnimation
                {
                    To = 1,
                    Duration = TimeSpan.FromSeconds(0.3),
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseInOut }
                };

                DoubleAnimation labelAnimation = new DoubleAnimation
                {
                    To = 1,
                    Duration = TimeSpan.FromSeconds(0.3),
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseInOut }
                };

                label.BeginAnimation(OpacityProperty, labelAnimation);
                border.BeginAnimation(OpacityProperty, opacityAnimation);
                border.BeginAnimation(MarginProperty, marginAnimation);

                isOn = !isOn;
            }

            else
            {
                ThicknessAnimation marginAnimation = new ThicknessAnimation
                {
                    To = new Thickness(0, 0, 15, 0),
                    Duration = TimeSpan.FromSeconds(0.3),
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
                };

                DoubleAnimation opacityAnimation = new DoubleAnimation
                {
                    To = 0.7,
                    Duration = TimeSpan.FromSeconds(0.3),
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseInOut }
                };

                DoubleAnimation labelAnimation = new DoubleAnimation
                {
                    To = 0.5,
                    Duration = TimeSpan.FromSeconds(0.3),
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseInOut }
                };

                label.BeginAnimation(OpacityProperty, labelAnimation);
                border.BeginAnimation(OpacityProperty, opacityAnimation);
                border.BeginAnimation(MarginProperty, marginAnimation);

                isOn = !isOn;
            }
        }

        // SWITCHES
        private void SwitchSmartMode_Click(object sender, RoutedEventArgs e)
        {
            AppState.SettingsSmartMode = !AppState.SettingsSmartMode;
            SwitchAnimation(SwitchSmartModeBorder, LabelSmartMode, AppState.SettingsSmartMode);
        }

        private void SwitchFPSMode_Click(object sender, RoutedEventArgs e)
        {
            AppState.SettingsFPSMode = !AppState.SettingsFPSMode;
            SwitchAnimation(SwitchFPSModeBorder, LabelFPSMode, AppState.SettingsFPSMode);
        }

        private void SwitchBestGraph_Click(object sender, RoutedEventArgs e)
        {
            AppState.SettingsBestGraphMode = !AppState.SettingsBestGraphMode;
            SwitchAnimation(SwitchBestGraphBorder, LabelBestGraph, AppState.SettingsBestGraphMode);
        }


        // DROP-DOWN
        private void DropdownButtonVideoCard_Click(object sender, RoutedEventArgs e)
            => DropdownPopupVideoCard.IsOpen = !DropdownPopupVideoCard.IsOpen;

        private void DropdownListVideoCard_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DropdownListVideoCard.SelectedItem != null)
            {
                switch (DropdownListVideoCard.SelectedItem)
                {
                    case "NVIDIA":
                        AppState.SettingsVideoCard = "NVIDIA";
                        break;
                }
                DropdownButtonOptimizationLvl.Content = AppState.SettingsVideoCard;
            }

            DropdownPopupVideoCard.IsOpen = false;
        }

        private void DropdownButtonOptimizationLvl_Click(object sender, RoutedEventArgs e)
            => DropdownPopupOptimizationLvl.IsOpen = !DropdownPopupOptimizationLvl.IsOpen;

        private void DropdownListOptimizationLvl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DropdownListOptimizationLvl != null)
            {
                switch (DropdownListOptimizationLvl.SelectedItem)
                {
                    case "ВЫСОКИЙ":
                        AppState.OptimizeLevel = OptimizeLevel.High;
                        DropdownButtonOptimizationLvl.Content = "ВЫСОКИЙ";
                        break;
                    case "СРЕДНИЙ":
                        AppState.OptimizeLevel = OptimizeLevel.Medium;
                        DropdownButtonOptimizationLvl.Content = "СРЕДНИЙ";
                        break;
                    case "НИЗКИЙ":
                        AppState.OptimizeLevel = OptimizeLevel.Low;
                        DropdownButtonOptimizationLvl.Content = "НИЗКИЙ";
                        break;
                }
            }

            DropdownPopupOptimizationLvl.IsOpen = false;
        }

        // SWITCHES 2
        private void SwitchShadow_Click(object sender, RoutedEventArgs e)
        {
            AppState.SettingsShadow = !AppState.SettingsShadow;
            SwitchAnimation(SwitchShadowBorder, LabelShadow, AppState.SettingsShadow);
        }

        private void SwitchGrass_Click(object sender, RoutedEventArgs e)
        {
            AppState.SettingsGrass = !AppState.SettingsGrass;
            SwitchAnimation(SwitchGrassBorder, LabelGrass, AppState.SettingsGrass);
        }

        private void SwitchParticles_Click(object sender, RoutedEventArgs e)
        {
            AppState.SettingsPartickles = !AppState.SettingsPartickles;
            SwitchAnimation(SwitchParticlesBorder, LabelParticles, AppState.SettingsPartickles);
        }

        // RESET
        private void DropdownButtonReset_Click(object sender, RoutedEventArgs e)
            => DropdownPopupReset.IsOpen = !DropdownPopupReset.IsOpen;

        private void DropdownListReset_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DropdownListReset != null)
            {
                switch (DropdownListReset.SelectedItem)
                {
                    case "КОНФИГ":
                        AppState.ResetVariable = Settings.SettingsResetVariable.Config;
                        DropdownButtonReset.Content = "КОНФИГ";
                        break;
                    case "ПАРАМЕТР..":
                        AppState.ResetVariable = Settings.SettingsResetVariable.Options;
                        DropdownButtonReset.Content = "ПАРАМЕТР..";
                        break;
                    case "КАСТОМ":
                        AppState.ResetVariable = Settings.SettingsResetVariable.Custom;
                        DropdownButtonReset.Content = "КАСТОМ";
                        break;
                    case "ВСЕ":
                        AppState.ResetVariable = Settings.SettingsResetVariable.All;
                        DropdownButtonReset.Content = "ВСЕ";
                        break;
                }
            }

            DropdownPopupReset.IsOpen = false;
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            if (AppState.ResetVariable == Settings.SettingsResetVariable.Options) ResetData();
        }

        private void ResetData()
        {
            string path = @"Saves\Settings.json";

            if (!File.Exists(path))
            {
                new ErrorDialog("Файл сохранения \"Settings.json\" не был обнаружен").ShowDialog();
                return;
            }

            try
            {
                var settings = AppState.ToReset();
                string json = JsonSerializer.Serialize(settings, new JsonSerializerOptions
                {
                    WriteIndented = true,
                });


                File.WriteAllText(path, json);
                new InfoDialog("Успешно! Данные записаны в \"Settings.json\"").ShowDialog();
            }

            catch (Exception ex)
            {
                new ErrorDialog($"Непредвиденная ошибка во время сброса: {ex.Message}").ShowDialog();
            }
        }
    }
}
