using System.Windows;
using System.Windows.Input;
using System.Diagnostics;

namespace Moonlight_Optimize
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Opacity = 1; // сделать регулировку в настройках для прозрачности
        }

        private void OpenURL(string url)
        {
            ProcessStartInfo psi = new ProcessStartInfo()
            {
                FileName = @url,
                UseShellExecute = true
            };
            Process.Start(psi);

            if (!Topmost) Topmost = !Topmost;
            else Topmost = true;
        }

        private void ScrollButton_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            DragMove();
        }

        private void AccountButton_Click(object sender, RoutedEventArgs e)
        {
            string fontPath = @"C:\Users\Stase\source\repos\Moonlight_Optimize\Moonlight_Optimize\Fonts\Druk Wide Cyr.ttf";

            try
            {
                var collection = new System.Drawing.Text.PrivateFontCollection();
                collection.AddFontFile(fontPath);

                string fontName = collection.Families[0].Name;
                System.Windows.MessageBox.Show($"Имя шрифта: {fontName}");
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void Slider_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.RightButton == MouseButtonState.Pressed)
            {
                Slider.PointToScreen(new Point(1, 1));
            }
        }

        private void AddProfileButton_Click(object sender, RoutedEventArgs e) { }

        private void YoutubeLinkButton_Click(object sender, RoutedEventArgs e)
        {
            OpenURL("https://www.youtube.com/@escal3de");
        }

        private void TiktokLinkButton_Click(object sender, RoutedEventArgs e)
        {
            OpenURL("https://www.tiktok.com/@escal3de?_t=ZS-8z4QmzUhDOc&_r=1");
        }

        private void TelegramLinkButton_Click(object sender, RoutedEventArgs e)
        {
            OpenURL("https://t.me/escal3deit");
        }

        private void ButtonGameCS_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Выбрана игра CS");
        }

        private void ButtonGameFortnite_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Выбрана игра Fortnite");
        }

        private void ButtonGameGta_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Выбрана игра GTA");
        }

        private void ButtonGameValorant_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Выбрана игра VALORANT");
        }

        private void ButtonGameSquad_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Выбрана игра SQUAD");
        }

        private void ButtonGameCyberpunk_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Выбрана игра CYBERPUNK");
        }
    }
}