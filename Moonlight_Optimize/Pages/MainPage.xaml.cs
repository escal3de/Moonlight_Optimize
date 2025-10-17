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

        // сделать эту кнопку
        private void ChoiceGame (Game game, Button button)
        {
            AppState.ChoicedGame = game;
            AppState.GameID = int.Parse(button.Uid);
        }

        private void ButtonGameCS_Click(object sender, RoutedEventArgs e) => AppState.ChoicedGame = new Game("CS", AppState.OptimizeVariable);
        private void ButtonGameFortnite_Click(object sender, RoutedEventArgs e) => AppState.ChoicedGame = new Game("Fortnite", AppState.OptimizeVariable);
        private void ButtonGameGta_Click(object sender, RoutedEventArgs e) => AppState.ChoicedGame = new Game("GTA", AppState.OptimizeVariable);
        private void ButtonGameValorant_Click(object sender, RoutedEventArgs e) => AppState.ChoicedGame = new Game("Valorant", AppState.OptimizeVariable);
        private void ButtonGameSquad_Click(object sender, RoutedEventArgs e) => AppState.ChoicedGame = new Game("Squad", AppState.OptimizeVariable);
        private void ButtonGameCyberpunk_Click(object sender, RoutedEventArgs e) => AppState.ChoicedGame = new Game("Cyberpunk", AppState.OptimizeVariable);

        private void OptimizeButton_Click(object sender, RoutedEventArgs e)
        {
            if (AppState.ChoicedGame != null)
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

        bool isFlipped = AppState.IsFlipped;
        private void Button_Settings_Menu_Swipe_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new SettingsPage());
        }

        private void Button_Menu_Flip_Button(object sender, RoutedEventArgs e)
        {
            if (isFlipped)
            {
                FoldingAnimation();
            }
            else
            {
                OpeningAnimation();
            }
        }

        private void OpeningAnimation() 
        {
            Constellation.Visibility = Visibility.Hidden;
            isFlipped = !isFlipped;
            DoubleAnimation leftSideAnimtaion = new DoubleAnimation
            {
                From = 50,
                To = 219,
                Duration = TimeSpan.FromSeconds(0.3),
                EasingFunction = new CubicEase {EasingMode = EasingMode.EaseOut }
            };

            DoubleAnimation buttonMenu = new DoubleAnimation
            {
                From = 50,
                To = 219,
                Duration = TimeSpan.FromSeconds(0.3),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };

            DoubleAnimation arrowAnimation = new DoubleAnimation
            {
                To = 180,
                Duration = TimeSpan.FromSeconds(0.3),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };

            ThicknessAnimation imageAnimation = new ThicknessAnimation
            {
                From = new Thickness(0,0,0,0),
                To = new Thickness(0, 0, 170, 0),
                Duration = TimeSpan.FromSeconds(0.3),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };

            LeftSide.BeginAnimation(WidthProperty, leftSideAnimtaion);
            Button_Menu_Flip.BeginAnimation(WidthProperty, buttonMenu);
            ScrollMenuButtonImage.BeginAnimation(MarginProperty, imageAnimation);

            if (ScrollMenuButtonImage.RenderTransform is RotateTransform rotateTransform)
            {
                rotateTransform.BeginAnimation(RotateTransform.AngleProperty, arrowAnimation);
            }
            else
            {
                rotateTransform = new RotateTransform();
                ScrollMenuButtonImage.RenderTransform = rotateTransform;
                ScrollMenuButtonImage.RenderTransformOrigin = new Point(0.5, 0.5);
                rotateTransform.BeginAnimation(RotateTransform.AngleProperty, arrowAnimation);
            }

            CanvasAnimation(219);
        }

        private void FoldingAnimation() 
        {
            Constellation.Visibility = Visibility.Visible;
            isFlipped = !isFlipped;
            DoubleAnimation leftSideAnimtaion = new DoubleAnimation
            {
                From = 219,
                To = 50,
                Duration = TimeSpan.FromSeconds(0.3),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };

            DoubleAnimation buttonMenu = new DoubleAnimation
            {
                From = 219,
                To = 50,
                Duration = TimeSpan.FromSeconds(0.3),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };

            DoubleAnimation arrowAnimation = new DoubleAnimation
            {
                To = 0,
                Duration = TimeSpan.FromSeconds(0.3),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };

            ThicknessAnimation imageAnimation = new ThicknessAnimation
            {
                From = new Thickness(0, 0, 170, 0),
                To = new Thickness(0, 0, 0, 0),
                Duration = TimeSpan.FromSeconds(0.3),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };

            LeftSide.BeginAnimation(WidthProperty, leftSideAnimtaion);
            Button_Menu_Flip.BeginAnimation(WidthProperty, buttonMenu);
            ScrollMenuButtonImage.BeginAnimation(MarginProperty, imageAnimation);

            if (ScrollMenuButtonImage.RenderTransform is RotateTransform rotateTransform)
            {
                rotateTransform.BeginAnimation(RotateTransform.AngleProperty, arrowAnimation);
            }
            else
            {
                rotateTransform = new RotateTransform();
                ScrollMenuButtonImage.RenderTransform = rotateTransform;
                ScrollMenuButtonImage.RenderTransformOrigin = new Point(0.5, 0.5);
                rotateTransform.BeginAnimation(RotateTransform.AngleProperty, arrowAnimation);
            }

            CanvasAnimation(50);
        }

        private void CanvasAnimation(double width)
        {
            RectAnimation rectAnimation = new RectAnimation
            {
                To = new Rect(0, 0, width, 305),
                Duration = TimeSpan.FromSeconds(0.3),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };

            CanvasClip.BeginAnimation(RectangleGeometry.RectProperty, rectAnimation);
        }

        private void AccountButton_MouseEnter(object sender, MouseEventArgs e)
        {
            DoubleAnimation doubleAnimation = new DoubleAnimation
            {
                To = 177,
                Duration = TimeSpan.FromSeconds(0.3),
                EasingFunction = new CubicEase { EasingMode= EasingMode.EaseOut }
            };

            BorderForAccount.BeginAnimation(WidthProperty, doubleAnimation);
        }

        private void AccountButton_MouseLeave(object sender, MouseEventArgs e)
        {
            DoubleAnimation doubleAnimation = new DoubleAnimation
            {
                To = 50,
                Duration = TimeSpan.FromSeconds(0.3),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };

            BorderForAccount.BeginAnimation(WidthProperty, doubleAnimation);
        }
    }
}
