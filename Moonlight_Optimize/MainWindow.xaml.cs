using Moonlight_Optimize.Pages;
using System.Diagnostics;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Moonlight_Optimize
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new MainPage());
            Opacity = AppState.WindowOpacity; // сделать регулировку в настройках для прозрачности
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

        private void ChangeNavigationButtonsOpacity(string button)
        {
            switch (button)
            {
                case "Main":
                    Button_Main_Menu_Swipe.Opacity = 1;
                    Button_Settings_Menu_Swipe.Opacity = 0.5;
                    Button_Custom_Menu_Swipe.Opacity = 0.5;
                    Network_Menu_Swipe.Opacity = 0.5;
                    Updates_Menu_Swipe.Opacity = 0.5;
                    break; 
                case "Settings":
                    Button_Main_Menu_Swipe.Opacity = 0.5;
                    Button_Settings_Menu_Swipe.Opacity = 1;
                    Button_Custom_Menu_Swipe.Opacity = 0.5;
                    Network_Menu_Swipe.Opacity = 0.5;
                    Updates_Menu_Swipe.Opacity = 0.5;
                    break;
                case "Custom":
                    Button_Main_Menu_Swipe.Opacity = 0.5;
                    Button_Settings_Menu_Swipe.Opacity = 0.5;
                    Button_Custom_Menu_Swipe.Opacity = 1;
                    Network_Menu_Swipe.Opacity = 0.5;
                    Updates_Menu_Swipe.Opacity = 0.5;
                    break;
                case "Network":
                    Button_Main_Menu_Swipe.Opacity = 0.5;
                    Button_Settings_Menu_Swipe.Opacity = 0.5;
                    Button_Custom_Menu_Swipe.Opacity = 0.5;
                    Network_Menu_Swipe.Opacity = 1;
                    Updates_Menu_Swipe.Opacity = 0.5;
                    break;
                case "Updates":
                    Button_Main_Menu_Swipe.Opacity = 0.5;
                    Button_Settings_Menu_Swipe.Opacity = 0.5;
                    Button_Custom_Menu_Swipe.Opacity = 0.5;
                    Network_Menu_Swipe.Opacity = 0.5;
                    Updates_Menu_Swipe.Opacity = 1;
                    break;
            }
        }

        private void Button_Main_Menu_Swipe_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new MainPage());
            MainFrameButtons.Source = new Uri("Pages/Main/MainPageButtons.xaml", UriKind.Relative);
            ChangeNavigationButtonsOpacity("Main");
        }

        private void Button_Settings_Menu_Swipe_Click(object sender, RoutedEventArgs e) 
        {
            MainFrame.Navigate(new SettingsPage());
            MainFrameButtons.Source = new Uri("Pages/Settings/SettingsPageButtons.xaml", UriKind.Relative);
            ChangeNavigationButtonsOpacity("Settings");
        }

        private void Button_Custom_Menu_Swipe_Click(object sender, RoutedEventArgs e)
        {
            ChangeNavigationButtonsOpacity("Custom");
        }

        private void Network_Menu_Swipe_Click(object sender, RoutedEventArgs e)
        {
            ChangeNavigationButtonsOpacity("Network");
        }

        private void Updates_Menu_Swipe_Click(object sender, RoutedEventArgs e)
        {
            ChangeNavigationButtonsOpacity("Updates");
        }

        private void AddProfileButton_Click(object sender, RoutedEventArgs e) { }

        private void YoutubeLinkButton_Click(object sender, RoutedEventArgs e)
            => OpenURL("https://www.youtube.com/@escal3de");

        private void TiktokLinkButton_Click(object sender, RoutedEventArgs e)
            => OpenURL("https://www.tiktok.com/@escal3de?_t=ZS-8z4QmzUhDOc&_r=1");

        private void TelegramLinkButton_Click(object sender, RoutedEventArgs e)
            => OpenURL("https://t.me/escal3deit");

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

        private void AccountButton_Click(object sender, RoutedEventArgs e) { }

        bool isFlipped = false;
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
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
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
                From = new Thickness(0, 0, 0, 0),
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
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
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




        // АНИМКА ДЛЯ ПРОГИ, КОТОРАЯ АКТИВИРУЕТ МУНЛАЙТ

        //private void NavigateWithAnimation(Page page)
        //{
        //    DoubleAnimation fadeOut = new DoubleAnimation
        //    {
        //        From = 1,
        //        To = 0,
        //        Duration = TimeSpan.FromSeconds(0.2)
        //    };

        //    fadeOut.Completed += (s, _) =>
        //    {
        //        MainFrame.Navigate(page);

        //        DoubleAnimation fadeIn = new DoubleAnimation
        //        {
        //            From = 0,
        //            To = 1,
        //            Duration = TimeSpan.FromSeconds(0.3)
        //        };
        //        MainFrame.BeginAnimation(OpacityProperty, fadeIn);
        //    };

        //    MainFrame.BeginAnimation(OpacityProperty, fadeOut);
        //}

        //private void Start()
        //{
        //    if (!AdministatorModeCheck.IsRunningAsAdministrator())
        //    {
        //        AdministatorModeCheck.RequestAdministratorPrivileges();
        //        return;
        //    }

        //    MainFrame.Navigate(new MainPage());
        //}

    }
}