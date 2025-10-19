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

        private void SwitchAnimation(Border border, Label label, ref bool isOn)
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
        bool isOn1 = true;
        private void SwitchSmartMode_Click(object sender, RoutedEventArgs e)
        {
            SwitchAnimation(SwitchSmartModeBorder, LabelSmartMode, ref isOn1);
        }

        bool isOn2 = true;
        private void SwitchFPSMode_Click(object sender, RoutedEventArgs e)
        {
            SwitchAnimation(SwitchFPSModeBorder, LabelFPSMode, ref isOn2);
        }

        bool isOn3 = true;
        private void SwitchBestGraph_Click(object sender, RoutedEventArgs e)
        {
            SwitchAnimation(SwitchBestGraphBorder, LabelBestGraph, ref isOn3);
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
                    case "NVIDIA": DropdownButtonOptimizationLvl.Content = "NVIDIA";
                        break;
                }

                DropdownPopupVideoCard.IsOpen = false;
            }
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
                        DropdownButtonOptimizationLvl.Content = "ВЫСОКИЙ";
                        break;
                    case "СРЕДНИЙ":
                        DropdownButtonOptimizationLvl.Content = "СРЕДНИЙ";
                        break;
                    case "НИЗКИЙ":
                        DropdownButtonOptimizationLvl.Content = "НИЗКИЙ";
                        break;
                }
            }

            DropdownPopupOptimizationLvl.IsOpen = false;
        }

        // SWITCHES 2
        bool isOn4 = true;
        private void SwitchShadow_Click(object sender, RoutedEventArgs e)
        {
            SwitchAnimation(SwitchShadowBorder, LabelShadow, ref isOn4);
        }

        bool isOn5 = true;
        private void SwitchGrass_Click(object sender, RoutedEventArgs e)
        {
            SwitchAnimation(SwitchGrassBorder, LabelGrass, ref isOn5);
        }

        bool isOn6 = true;
        private void SwitchParticles_Click(object sender, RoutedEventArgs e)
        {
            SwitchAnimation(SwitchParticlesBorder, LabelParticles, ref isOn6);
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
                        DropdownButtonReset.Content = "КОНФИГ";
                        break;
                    case "ПАРАМЕТР..":
                        DropdownButtonReset.Content = "ПАРАМЕТР..";
                        break;
                    case "КАСТОМ":
                        DropdownButtonReset.Content = "КАСТОМ";
                        break;
                    case "ВСЕ":
                        DropdownButtonReset.Content = "ВСЕ";
                        break;
                }
            }

            DropdownPopupReset.IsOpen = false;
        }
    }
}
