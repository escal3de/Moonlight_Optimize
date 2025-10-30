using Moonlight_Optimize.DialogBoxes;
using Moonlight_Optimize.Games;
using Moonlight_Optimize.Optimize;
using Moonlight_Optimize.Pages;
using Moonlight_Optimize.Tools;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Moonlight_Optimize
{
    /// <summary>
    /// Логика взаимодействия для ChoiceDialog.xaml
    /// </summary>
    public partial class ChoiceDialog : Window
    {
        public ChoiceDialog()
        {
            InitializeComponent();
            AnimationMainWindowOpacity(true);

            GameChoicedLabel.Content = AppState.ChoicedGame;

            var variable = new List<string>
            {
                "СКОРОСТЬ",
                "КАЧЕСТВО",
                "КАРТОШКА",
                "СБРОСИТЬ"
            };

            DropdownList.ItemsSource = variable;
        }

        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e) => DragMove();
        private async void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            AnimationMainWindowOpacity(false);
            await Task.Delay(300);
            Close();
        }
        private void DropdownButton_Click(object sender, RoutedEventArgs e) => DropdownPopup.IsOpen = !DropdownPopup.IsOpen;

        private void DropdownList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DropdownList.SelectedItem != null)
            {
                switch (DropdownList.SelectedItem)
                {
                    case "СБРОСИТЬ":
                        AppState.OptimizeVariable = OptimizeVariable.None;
                        DropdownButton.Content = "СБРОСИТЬ";
                        break;
                    case "СКОРОСТЬ":
                        AppState.OptimizeVariable = OptimizeVariable.Speed;
                        DropdownButton.Content = "СКОРОСТЬ";
                        break;
                    case "КАЧЕСТВО":
                        AppState.OptimizeVariable = OptimizeVariable.Quality;
                        DropdownButton.Content = "КАЧЕСТВО";
                        break;
                    case "КАРТОШКА":
                        AppState.OptimizeVariable = OptimizeVariable.Potato;
                        DropdownButton.Content = "КАРТОШКА";
                        break;
                }
            }

            DropdownPopup.IsOpen = false;
        }

        private void ClaimSettingsButton_Click(object sender, RoutedEventArgs e)
        {
            var claimSettings = new ClaimSettings(AppState.ChoicedGame.ToString(), AppState.OptimizeVariable);
            claimSettings.Claim();
        }

        public void AnimationMainWindowOpacity(bool isOpen)
        {
            if (isOpen)
            {
                DoubleAnimation doubleAnimation = new DoubleAnimation
                {
                    From = 0,
                    To = AppState.WindowOpacity,
                    Duration = TimeSpan.FromSeconds(0.3),
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
                };

                Border_Main.BeginAnimation(OpacityProperty, doubleAnimation);
            }

            else
            {
                DoubleAnimation doubleAnimation = new DoubleAnimation
                {
                    From = AppState.WindowOpacity,
                    To = 0,
                    Duration = TimeSpan.FromSeconds(0.3),
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
                };

                Border_Main.BeginAnimation(OpacityProperty, doubleAnimation);
            }
        }
    }
}
