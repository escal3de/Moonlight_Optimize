using Moonlight_Optimize.DialogBoxes;
using Moonlight_Optimize.Games;
using Moonlight_Optimize.Tools;
using System.Diagnostics;
using System.Windows;
using System.Windows.Input;
using System.Windows.Controls;

namespace Moonlight_Optimize.Pages
{
    public partial class MainPage : Page
    {
        public static Game? ChoicedGame { get; set; }
        public static OptimizeVariable OptimizeVariable { get; set; } = OptimizeVariable.None;
        public MainPage()
        {
            InitializeComponent();
        }

        private void OpenURL(string url)
        {
            ProcessStartInfo psi = new ProcessStartInfo()
            {
                FileName = @url,
                UseShellExecute = true
            };
            Process.Start(psi);

            //if (!Topmost) Topmost = !Topmost;
            //else Topmost = true;
        }

        private void PlayButtonSound(object sender, RoutedEventArgs e)
        {
            using (var soundPlayer = new PlayButtonSound(@"Sound\Click.wav"))
            {
                soundPlayer.Play();
            }
        }

        private void ScrollButton_Click(object sender, RoutedEventArgs e) 
        {
            var window = Window.GetWindow(this);
            window.WindowState = WindowState.Minimized; 
        }
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            var window = Window.GetWindow(this);
            window.Close();
        }
        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            var window = Window.GetWindow(this);
            window.DragMove();
        }

        private void AccountButton_Click(object sender, RoutedEventArgs e) { }

        private void Slider_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.RightButton == MouseButtonState.Pressed)
            {
                Slider.PointToScreen(new Point(1, 1));
            }
        }

        private void AddProfileButton_Click(object sender, RoutedEventArgs e) { }

        private void YoutubeLinkButton_Click(object sender, RoutedEventArgs e)
            => OpenURL("https://www.youtube.com/@escal3de");

        private void TiktokLinkButton_Click(object sender, RoutedEventArgs e)
            => OpenURL("https://www.tiktok.com/@escal3de?_t=ZS-8z4QmzUhDOc&_r=1");

        private void TelegramLinkButton_Click(object sender, RoutedEventArgs e)
            => OpenURL("https://t.me/escal3deit");

        private void ButtonGameCS_Click(object sender, RoutedEventArgs e) => ChoicedGame = new Game("CS", OptimizeVariable);
        private void ButtonGameFortnite_Click(object sender, RoutedEventArgs e) => ChoicedGame = new Game("Fortnite", OptimizeVariable);
        private void ButtonGameGta_Click(object sender, RoutedEventArgs e) => ChoicedGame = new Game("GTA", OptimizeVariable);
        private void ButtonGameValorant_Click(object sender, RoutedEventArgs e) => ChoicedGame = new Game("Valorant", OptimizeVariable);
        private void ButtonGameSquad_Click(object sender, RoutedEventArgs e) => ChoicedGame = new Game("Squad", OptimizeVariable);
        private void ButtonGameCyberpunk_Click(object sender, RoutedEventArgs e) => ChoicedGame = new Game("Cyberpunk", OptimizeVariable);

        private void OptimizeButton_Click(object sender, RoutedEventArgs e)
        {
            if (ChoicedGame != null)
            {
                var choiceDialog = new ChoiceDialog();
                choiceDialog.ShowDialog();
            }

            else
            {
                var errorDialog = new ErrorDialog("Выберите игру.");
                errorDialog.ShowDialog();
            }
        }



        private void Button_Settings_Menu_Swipe_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new SettingsPage());
        }
    }
}