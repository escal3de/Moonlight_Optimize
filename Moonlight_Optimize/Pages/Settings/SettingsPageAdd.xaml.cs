using Moonlight_Optimize.DialogBoxes;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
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

namespace Moonlight_Optimize.Pages.Settings
{
    /// <summary>
    /// Логика взаимодействия для SettingsPageAdd.xaml
    /// </summary>
    public partial class SettingsPageAdd : Page
    {
        public SettingsPageAdd()
        {
            InitializeComponent();
            LoadSettings();
            ApplyStates();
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
            SetSwitchState(SwitchAnimationModeBorder, LabelAnimationMode, AppState.SettingsAnimationMode);
            SetSwitchState(SwitchSoundModeBorder, LabelSoundMode, AppState.SettingsSoundMode);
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
        private void SwitchAnimationMode_Click(object sender, RoutedEventArgs e)
        {
            AppState.SettingsAnimationMode = !AppState.SettingsAnimationMode;
            SwitchAnimation(SwitchAnimationModeBorder, LabelAnimationMode, AppState.SettingsAnimationMode);
        }

        private void SwitchSoundMode_Click(object sender, RoutedEventArgs e)
        {
            AppState.SettingsSoundMode = !AppState.SettingsSoundMode;
            SwitchAnimation(SwitchSoundModeBorder, LabelSoundMode, AppState.SettingsSoundMode);
        }
    }
}
