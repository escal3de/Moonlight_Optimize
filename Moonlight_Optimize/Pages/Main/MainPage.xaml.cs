using Moonlight_Optimize.DialogBoxes;
using Moonlight_Optimize.Games;
using Moonlight_Optimize.Tools;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;

namespace Moonlight_Optimize.Pages
{
    public partial class MainPage : Page
    {
        public MainPage()
        {
            InitializeComponent();
        }

        // реализовать слайдер через textbox со свойствами как у ErrorDialog
        private void Slider_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.RightButton == MouseButtonState.Pressed)
            {

            }
        }

        private void ButtonGameCS_Click(object sender, RoutedEventArgs e) => AppState.ChoicedGame = new Game("CS", AppState.OptimizeVariable);
        private void ButtonGameFortnite_Click(object sender, RoutedEventArgs e) => AppState.ChoicedGame = new Game("Fortnite", AppState.OptimizeVariable);
        private void ButtonGameGta_Click(object sender, RoutedEventArgs e) => AppState.ChoicedGame = new Game("GTA", AppState.OptimizeVariable);
        private void ButtonGameValorant_Click(object sender, RoutedEventArgs e) => AppState.ChoicedGame = new Game("Valorant", AppState.OptimizeVariable);
        private void ButtonGameSquad_Click(object sender, RoutedEventArgs e) => AppState.ChoicedGame = new Game("Squad", AppState.OptimizeVariable);
        private void ButtonGameCyberpunk_Click(object sender, RoutedEventArgs e) => AppState.ChoicedGame = new Game("Cyberpunk", AppState.OptimizeVariable);
    }
}
