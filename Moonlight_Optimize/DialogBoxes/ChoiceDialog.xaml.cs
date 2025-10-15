using Moonlight_Optimize.DialogBoxes;
using Moonlight_Optimize.Games;
using Moonlight_Optimize.Optimize;
using Moonlight_Optimize.Tools;
using Moonlight_Optimize.Pages;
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

            GameChoicedLabel.Content = MainPage.ChoicedGame;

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
        private void CloseButton_Click(object sender, RoutedEventArgs e) => Close();
        private void DropdownButton_Click(object sender, RoutedEventArgs e) => DropdownPopup.IsOpen = !DropdownPopup.IsOpen;

        private void DropdownList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DropdownList.SelectedItem != null)
            {
                switch (DropdownList.SelectedItem)
                {
                    case "СБРОСИТЬ":
                        MainPage.OptimizeVariable = OptimizeVariable.None;
                        DropdownButton.Content = "СБРОСИТЬ";
                        break;
                    case "СКОРОСТЬ":
                        MainPage.OptimizeVariable = OptimizeVariable.Speed;
                        DropdownButton.Content = "СКОРОСТЬ";
                        break;
                    case "КАЧЕСТВО":
                        MainPage.OptimizeVariable = OptimizeVariable.Quality;
                        DropdownButton.Content = "КАЧЕСТВО";
                        break;
                    case "КАРТОШКА":
                        MainPage.OptimizeVariable = OptimizeVariable.Potato;
                        DropdownButton.Content = "КАРТОШКА";
                        break;
                }
            }

            DropdownPopup.IsOpen = false;
        }

        private void ClaimSettingsButton_Click(object sender, RoutedEventArgs e)
        {
            var claimSettings = new ClaimSettings(MainPage.ChoicedGame.ToString(), MainPage.OptimizeVariable);
            claimSettings.Claim();
        }

        private void PlayButtonSound(object sender, RoutedEventArgs e)
        {
            new PlayButtonSound(@"Sound\Click.wav").Play();
        }
    }
}
