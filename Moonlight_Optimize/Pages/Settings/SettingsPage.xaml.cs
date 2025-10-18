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
    }
}
