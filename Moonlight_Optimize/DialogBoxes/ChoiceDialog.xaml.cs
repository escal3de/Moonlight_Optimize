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
using Moonlight_Optimize.DialogBoxes;
using Moonlight_Optimize.Games;
using Moonlight_Optimize.Optimize;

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

            GameChoicedLabel.Content = MainWindow.ChoicedGame;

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
                        MainWindow.optimizeVariable = Games.OptimizeVariable.None;
                        DropdownButton.Content = "СБРОСИТЬ";
                        break;
                    case "СКОРОСТЬ":
                        MainWindow.optimizeVariable = Games.OptimizeVariable.Speed;
                        DropdownButton.Content = "СКОРОСТЬ";
                        break;
                    case "КАЧЕСТВО":
                        MainWindow.optimizeVariable = Games.OptimizeVariable.Quality;
                        DropdownButton.Content = "КАЧЕСТВО";
                        break;
                    case "КАРТОШКА":
                        MainWindow.optimizeVariable = Games.OptimizeVariable.Potato;
                        DropdownButton.Content = "КАРТОШКА";
                        break;
                }
            }

            DropdownPopup.IsOpen = false;
        }

        private void ClaimSettingsButton_Click(object sender, RoutedEventArgs e)
        {
            var graphics = new Graphics();
            string @path = string.Empty;

            switch (MainWindow.ChoicedGame.ToString(), MainWindow.optimizeVariable)
            {
                case ("Fortnite", OptimizeVariable.None):
                    path = @"C:\Users\Stase\source\repos\Moonlight_Optimize\Moonlight_Optimize\Optimize\Configs\Fortnite\Fortnite.nip";
                    break;

                case ("Fortnite", OptimizeVariable.Speed):
                    path = @"Optimize\Configs\Fortnite\Fortnite (optimize).nip";
                    break;

                case ("Fortnite", OptimizeVariable.Potato):
                    path = @"Optimize\Configs\Fortnite\Fortnite (p).nip";
                    break;
            }

            graphics.ApplyNipProfile(path, MainWindow.ChoicedGame.ToString());
        }
    }
}
