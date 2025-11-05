using Moonlight_Optimize.DialogBoxes;
using Moonlight_Optimize.Pages;
using Moonlight_Optimize.Pages.Account;
using Moonlight_Optimize.Pages.Custom;
using Moonlight_Optimize.Pages.Network;
using Moonlight_Optimize.Pages.Plugins;
using Moonlight_Optimize.Pages.Settings;
using System.Diagnostics;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Navigation;
using System.IO;

namespace Moonlight_Optimize
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            AnimationMainWindowOpacity(true);
            MainFrame.Navigated += ScrollBorderAddEvent;
            MainFrame.Navigated += ShowSwitchButtonForSettings;
            MainFrame.Navigated += SaveActualSettingsPage;
            Border_Add.Visibility = Visibility.Hidden;
            MainFrame.Navigate(new MainPage());
            Opacity = AppState.WindowOpacity;
        }

        private async void ScrollBorderAddEvent(object sender, NavigationEventArgs e)
        {
            ThicknessAnimation thicknessAnimation = new ThicknessAnimation
            {
                From = new Thickness(820, 0, 0, 0),
                To = new Thickness(570, 0, 0, 0),
                Duration = TimeSpan.FromSeconds(0.3),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut },
            };

            DoubleAnimation doubleAnimation = new DoubleAnimation
            {
                From = 1,
                To = 0,
                Duration = TimeSpan.FromSeconds(0.5),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut },
            };

            Border_Add.BeginAnimation(MarginProperty, thicknessAnimation);
            Border_Add.BeginAnimation(OpacityProperty, doubleAnimation);

            await Task.Delay(500);

            Border_Add.Visibility = Visibility.Collapsed;
        }

        private Type? _previousPageType;
        private void ShowSwitchButtonForSettings(object sender, NavigationEventArgs e)
        {
            if (MainFrame.Content is SettingsPage || MainFrame.Content is SettingsPageAdd)
            {
                ThicknessAnimation thicknessAnimation = new ThicknessAnimation
                {
                    From = new Thickness(0, 0, 146, 0),
                    To = new Thickness(0, 0, 146, 20),
                    Duration = TimeSpan.FromSeconds(0.3),
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut },
                };

                DoubleAnimation doubleAnimation = new DoubleAnimation
                {
                    From = 0.1,
                    To = 1,
                    Duration = TimeSpan.FromSeconds(0.3),
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut },
                };

                SwitchButtonForSettings.Visibility = Visibility.Visible;

                if (!(_previousPageType == typeof(SettingsPage) || _previousPageType == typeof(SettingsPageAdd)))
                    CanvasForButtonsForSettings.BeginAnimation(MarginProperty, thicknessAnimation);

                CanvasForButtonsForSettings.BeginAnimation(OpacityProperty, doubleAnimation);
            }

            else SwitchButtonForSettings.Visibility = Visibility.Hidden;

            _previousPageType = MainFrame.Content?.GetType();
        }

        private void SaveActualSettingsPage(object sender, NavigationEventArgs e)
        {
            if (e.Content is SettingsPage)
            {
                AppState.SettingsActivePage = "SettingsPage";
            }

            if (e.Content is SettingsPageAdd)
            {
                AppState.SettingsActivePage = "SettingsPageAdd";
            }

            Save();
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

        private void AnimationBetweenSwipe(string button)
        {
            ChangeNavigationButtonsOpacity(button);
            FrameAnimation(CanvasMainFrame);
            FrameAnimationForButtons(CanvasMainFrameButtons);
        }

        private void FrameAnimation(Canvas canvas)
        {
            ThicknessAnimation thicknessAnimation = new ThicknessAnimation
            {
                From = new Thickness(129, 40, 15, 0),
                To = new Thickness(129, 20, 15, 20),
                Duration = TimeSpan.FromSeconds(0.3),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut },
            };

            DoubleAnimation doubleAnimation = new DoubleAnimation
            {
                From = 0.1,
                To = 1,
                Duration = TimeSpan.FromSeconds(0.3),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut },
            };

            canvas.BeginAnimation(MarginProperty, thicknessAnimation);
            canvas.BeginAnimation(OpacityProperty, doubleAnimation);
        }

        private void CircleAnimation(Border border, double from, double to)
        {
            DoubleAnimation doubleAnimation = new DoubleAnimation
            {
                From = from,
                To = to,
                Duration = TimeSpan.FromSeconds(0.3),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut },
            };

            border.BeginAnimation(OpacityProperty, doubleAnimation);
        }

        private void FrameAnimationSettings(Frame frame)
        {
            DoubleAnimation opacityAnimation = new DoubleAnimation
            {
                From = 0,
                To = 1,
                Duration = TimeSpan.FromSeconds(0.7),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut },
            };

            frame.BeginAnimation(OpacityProperty, opacityAnimation);
        }

        private void FrameAnimationForButtons(Canvas canvas)
        {
            ThicknessAnimation thicknessAnimation = new ThicknessAnimation
            {
                From = new Thickness(401, -7, 18, 3),
                To = new Thickness(401, 7, 18, 13),
                Duration = TimeSpan.FromSeconds(0.3),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut },
            };

            DoubleAnimation doubleAnimation = new DoubleAnimation
            {
                From = 0.1,
                To = 1,
                Duration = TimeSpan.FromSeconds(0.3),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut },
            };

            canvas.BeginAnimation(MarginProperty, thicknessAnimation);
            canvas.BeginAnimation(OpacityProperty, doubleAnimation);
        }

        private void NavigationButtonsOpacityAnimation(Button button, bool isActive)
        {
            if (isActive)
            {
                DoubleAnimation buttonAnimation = new DoubleAnimation
                {
                    To = 1,
                    Duration = TimeSpan.FromSeconds(0.5),
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
                };

                button.BeginAnimation(OpacityProperty, buttonAnimation);
            }

            else
            {
                DoubleAnimation buttonAnimation = new DoubleAnimation
                {
                    To = 0.5,
                    Duration = TimeSpan.FromSeconds(0.5),
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
                };

                button.BeginAnimation(OpacityProperty, buttonAnimation);
            }
        }

        private void AccountLabelOpacityAnimation(Label label, bool isActive)
        {
            if (isActive)
            {
                DoubleAnimation labelAnimation = new DoubleAnimation
                {
                    To = 1,
                    Duration = TimeSpan.FromSeconds(0.5),
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
                };

                label.BeginAnimation(OpacityProperty, labelAnimation);
            }

            else
            {
                DoubleAnimation labelAnimation = new DoubleAnimation
                {
                    To = 0.5,
                    Duration = TimeSpan.FromSeconds(0.5),
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
                };

                label.BeginAnimation(OpacityProperty, labelAnimation);
            }
        }

        private void ChangeNavigationButtonsOpacity(string button)
        {
            switch (button)
            {
                case "Main":
                    NavigationButtonsOpacityAnimation(Button_Main_Menu_Swipe, true);
                    NavigationButtonsOpacityAnimation(Button_Settings_Menu_Swipe, false);
                    NavigationButtonsOpacityAnimation(Button_Custom_Menu_Swipe, false);
                    NavigationButtonsOpacityAnimation(Button_Network_Menu_Swipe, false);
                    NavigationButtonsOpacityAnimation(Button_Plugins_Menu_Swipe, false);
                    AccountLabelOpacityAnimation(LabelAccount, false);
                    break;
                case "Settings":
                    NavigationButtonsOpacityAnimation(Button_Main_Menu_Swipe, false);
                    NavigationButtonsOpacityAnimation(Button_Settings_Menu_Swipe, true);
                    NavigationButtonsOpacityAnimation(Button_Custom_Menu_Swipe, false);
                    NavigationButtonsOpacityAnimation(Button_Network_Menu_Swipe, false);
                    NavigationButtonsOpacityAnimation(Button_Plugins_Menu_Swipe, false);
                    AccountLabelOpacityAnimation(LabelAccount, false);
                    break;
                case "Custom":
                    NavigationButtonsOpacityAnimation(Button_Main_Menu_Swipe, false);
                    NavigationButtonsOpacityAnimation(Button_Settings_Menu_Swipe, false);
                    NavigationButtonsOpacityAnimation(Button_Custom_Menu_Swipe, true);
                    NavigationButtonsOpacityAnimation(Button_Network_Menu_Swipe, false);
                    NavigationButtonsOpacityAnimation(Button_Plugins_Menu_Swipe, false);
                    AccountLabelOpacityAnimation(LabelAccount, false);
                    break;
                case "Network":
                    NavigationButtonsOpacityAnimation(Button_Main_Menu_Swipe, false);
                    NavigationButtonsOpacityAnimation(Button_Settings_Menu_Swipe, false);
                    NavigationButtonsOpacityAnimation(Button_Custom_Menu_Swipe, false);
                    NavigationButtonsOpacityAnimation(Button_Network_Menu_Swipe, true);
                    NavigationButtonsOpacityAnimation(Button_Plugins_Menu_Swipe, false);
                    AccountLabelOpacityAnimation(LabelAccount, false);
                    break;
                case "Updates":
                    NavigationButtonsOpacityAnimation(Button_Main_Menu_Swipe, false);
                    NavigationButtonsOpacityAnimation(Button_Settings_Menu_Swipe, false);
                    NavigationButtonsOpacityAnimation(Button_Custom_Menu_Swipe, false);
                    NavigationButtonsOpacityAnimation(Button_Network_Menu_Swipe, false);
                    NavigationButtonsOpacityAnimation(Button_Plugins_Menu_Swipe, true);
                    AccountLabelOpacityAnimation(LabelAccount, false);
                    break;
                case "Account":
                    NavigationButtonsOpacityAnimation(Button_Main_Menu_Swipe, false);
                    NavigationButtonsOpacityAnimation(Button_Settings_Menu_Swipe, false);
                    NavigationButtonsOpacityAnimation(Button_Custom_Menu_Swipe, false);
                    NavigationButtonsOpacityAnimation(Button_Network_Menu_Swipe, false);
                    NavigationButtonsOpacityAnimation(Button_Plugins_Menu_Swipe, false);
                    AccountLabelOpacityAnimation(LabelAccount, true);
                    break;
            }
        }

        private void AnimationForScrollWindow()
        {
            DoubleAnimation opacityAnimation = new DoubleAnimation
            {
                To = 0,
                Duration = TimeSpan.FromSeconds(0.3),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut },
                FillBehavior = FillBehavior.Stop
            };

            opacityAnimation.Completed += (sender, e) =>
            {
                WindowState = WindowState.Minimized;
                Border_Main.Opacity = 1;
            };

            Border_Main.BeginAnimation(OpacityProperty, opacityAnimation);
        }


        // ---------------------- NAVIGATION ----------------------
        private void Button_Main_Menu_Swipe_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new MainPage());
            MainFrameButtons.Source = new Uri("Pages/Main/MainPageButtons.xaml", UriKind.Relative);
            AnimationBetweenSwipe("Main");
        }

        private void Button_Settings_Menu_Swipe_Click(object sender, RoutedEventArgs e)
        {
            if (AppState.SettingsActivePage == "SettingsPage") MainFrame.Navigate(new SettingsPage());
            else MainFrame.Navigate(new SettingsPageAdd());

            MainFrameButtons.Source = new Uri("Pages/Settings/SettingsPageButtons.xaml", UriKind.Relative);
            AnimationBetweenSwipe("Settings");
        }

        private void Button_Custom_Menu_Swipe_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new CustomPage());
            MainFrameButtons.Source = new Uri("Pages/Custom/CustomPageButtons.xaml", UriKind.Relative);
            AnimationBetweenSwipe("Custom");
        }

        private void Button_Network_Menu_Swipe_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new NetworkPage());
            MainFrameButtons.Source = new Uri("Pages/Network/NetworkPageButtons.xaml", UriKind.Relative);
            AnimationBetweenSwipe("Network");
        }

        private void Button_Plugins_Menu_Swipe_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new PluginsPage());
            MainFrameButtons.Source = new Uri("Pages/Plugins/PluginsPageButtons.xaml", UriKind.Relative);
            AnimationBetweenSwipe("Updates");
        }

        private void AccountButton_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new AccountPage());
            MainFrameButtons.Source = new Uri("Pages/Account/AccountPageButtons.xaml", UriKind.Relative);
            AnimationBetweenSwipe("Account");
        }
        // --------------------------------------------------------



        // ---------------------- SOCIALS ----------------------
        private void YoutubeLinkButton_Click(object sender, RoutedEventArgs e)
            => OpenURL("https://www.youtube.com/@escal3de");

        private void TiktokLinkButton_Click(object sender, RoutedEventArgs e)
            => OpenURL("https://www.tiktok.com/@escal3de?_t=ZS-8z4QmzUhDOc&_r=1");

        private void TelegramLinkButton_Click(object sender, RoutedEventArgs e)
            => OpenURL("https://t.me/escal3deit");
        // -----------------------------------------------------



        private async void ScrollButton_Click(object sender, RoutedEventArgs e)
            => AnimationForScrollWindow();

        private async void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            AnimationMainWindowOpacity(false);
            await Task.Delay(500);
            Close();
        }

        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
            => DragMove();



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
            isFlipped = !isFlipped;

            DoubleAnimation constellationAnimation = new DoubleAnimation
            {
                From = 1,
                To = 0,
                Duration = TimeSpan.FromSeconds(0.3),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };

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

            Constellation.BeginAnimation(OpacityProperty, constellationAnimation);
            Constellation.Visibility = Visibility.Hidden;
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
            isFlipped = !isFlipped;

            DoubleAnimation constellationAnimation = new DoubleAnimation
            {
                From = 0,
                To = 1,
                Duration = TimeSpan.FromSeconds(0.3),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };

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

            Constellation.BeginAnimation(OpacityProperty, constellationAnimation);
            Constellation.Visibility = Visibility.Visible;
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
                Duration = TimeSpan.FromSeconds(0.5),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };

            BorderForAccount.BeginAnimation(WidthProperty, doubleAnimation);
        }



        public void AnimationMainWindowOpacity(bool isOpen)
        {
            if (isOpen)
            {
                DoubleAnimation doubleAnimation = new DoubleAnimation
                {
                    From = 0,
                    To = AppState.WindowOpacity,
                    Duration = TimeSpan.FromSeconds(0.9),
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
                };

                Border_Main.BeginAnimation(OpacityProperty, doubleAnimation);
                Border_Add.BeginAnimation(OpacityProperty, doubleAnimation);
            }

            else
            {
                DoubleAnimation doubleAnimation = new DoubleAnimation
                {
                    From = AppState.WindowOpacity,
                    To = 0,
                    Duration = TimeSpan.FromSeconds(0.5),
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
                };

                Border_Main.BeginAnimation(OpacityProperty, doubleAnimation);
                Border_Add.BeginAnimation(OpacityProperty, doubleAnimation);
            }
        }

        private async void SwitchButtonForSettings_Click(object sender, RoutedEventArgs e)
        {
            if (MainFrame.Content is SettingsPage)
            {
                CircleAnimation(CircleSettingsPage, 1, 0.5);
                FrameAnimationSettings(MainFrame);
                CircleAnimation(CircleSettingsPageAdd, 0.5, 1);

                MainFrame.Navigate(new SettingsPageAdd());
            }

            else
            {
                CircleAnimation(CircleSettingsPage, 0.5, 1);
                FrameAnimationSettings(MainFrame);
                CircleAnimation(CircleSettingsPageAdd, 1, 0.5);

                MainFrame.Navigate(new SettingsPage());
            }
        }

        private void Save()
        {
            string path = @"Saves\Settings.json";

            if (!File.Exists(path))
            {
                new ErrorDialog("Файл сохранения \"Settings.json\" не был обнаружен").ShowDialog();
                return;
            }

            try
            {
                var settings = AppState.ToSerializable();
                string json = JsonSerializer.Serialize(settings, new JsonSerializerOptions
                {
                    WriteIndented = true,
                });

                File.WriteAllText(path, json);
            }

            catch (Exception ex)
            {
                new ErrorDialog($"Непредвиденная ошибка во время сохранения: {ex.Message}").ShowDialog();
            }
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