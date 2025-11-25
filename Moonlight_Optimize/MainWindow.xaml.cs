using Moonlight_Optimize.Animations;
using Moonlight_Optimize.Pages;
using Moonlight_Optimize.Pages.Account;
using Moonlight_Optimize.Pages.Custom;
using Moonlight_Optimize.Pages.Network;
using Moonlight_Optimize.Pages.Plugins;
using Moonlight_Optimize.Pages.Settings;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Navigation;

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

        private async void ScrollBorder()
        {
            Border_Add.DefaultCanvasAnimation(new Thickness(820, 0, 0, 0), new Thickness(570, 0, 0, 0), 1, 0);

            await Task.Delay(500);

            Border_Add.Visibility = Visibility.Collapsed;
            AppState.BorderAddIsActive = true;
        }
        private async void ScrollBorderAddEvent(object sender, NavigationEventArgs e)
            => ScrollBorder();

        private Type? _previousPageType;
        private void ShowSwitchButtonForSettings(object sender, NavigationEventArgs e)
        {
            if (MainFrame.Content is SettingsPage || MainFrame.Content is SettingsPageAdd)
            {
                SwitchButtonForSettings.Visibility = Visibility.Visible;

                if (!(_previousPageType == typeof(SettingsPage) || _previousPageType == typeof(SettingsPageAdd)))
                    CanvasForButtonsForSettings.DefaultMarginAnimation(new Thickness(0, 0, 146, 0), new Thickness(0, 0, 146, 20));

                CanvasForButtonsForSettings.DefaultOpacityAnimation(1);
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
            CanvasMainFrame.DefaultCanvasAnimation(new Thickness(129, 40, 15, 0), new Thickness(129, 20, 15, 20), 0.1, 1);
            CanvasMainFrameButtons.DefaultCanvasAnimation(new Thickness(401, -7, 18, 3), new Thickness(401, 7, 18, 13), 0.1, 1);
        }

        private void NavigationButtonsOpacity(Button button, bool isActive)
        {
            if (isActive) button.DefaultOpacityAnimation(1);

            else button.DefaultOpacityAnimation(0.5);
        }

        private void AccountLabelOpacity(Label label, bool isActive)
        {
            if (isActive) label.DefaultOpacityAnimation(1);

            else label.DefaultOpacityAnimation(0.5);
        }

        private void ChangeNavigationButtonsOpacity(string button)
        {
            switch (button)
            {
                case "Main":
                    NavigationButtonsOpacity(Button_Main_Menu_Swipe, true);
                    NavigationButtonsOpacity(Button_Settings_Menu_Swipe, false);
                    NavigationButtonsOpacity(Button_Custom_Menu_Swipe, false);
                    NavigationButtonsOpacity(Button_Network_Menu_Swipe, false);
                    NavigationButtonsOpacity(Button_Plugins_Menu_Swipe, false);
                    AccountLabelOpacity(LabelAccount, false);
                    break;
                case "Settings":
                    NavigationButtonsOpacity(Button_Main_Menu_Swipe, false);
                    NavigationButtonsOpacity(Button_Settings_Menu_Swipe, true);
                    NavigationButtonsOpacity(Button_Custom_Menu_Swipe, false);
                    NavigationButtonsOpacity(Button_Network_Menu_Swipe, false);
                    NavigationButtonsOpacity(Button_Plugins_Menu_Swipe, false);
                    AccountLabelOpacity(LabelAccount, false);
                    break;
                case "Custom":
                    NavigationButtonsOpacity(Button_Main_Menu_Swipe, false);
                    NavigationButtonsOpacity(Button_Settings_Menu_Swipe, false);
                    NavigationButtonsOpacity(Button_Custom_Menu_Swipe, true);
                    NavigationButtonsOpacity(Button_Network_Menu_Swipe, false);
                    NavigationButtonsOpacity(Button_Plugins_Menu_Swipe, false);
                    AccountLabelOpacity(LabelAccount, false);
                    break;
                case "Network":
                    NavigationButtonsOpacity(Button_Main_Menu_Swipe, false);
                    NavigationButtonsOpacity(Button_Settings_Menu_Swipe, false);
                    NavigationButtonsOpacity(Button_Custom_Menu_Swipe, false);
                    NavigationButtonsOpacity(Button_Network_Menu_Swipe, true);
                    NavigationButtonsOpacity(Button_Plugins_Menu_Swipe, false);
                    AccountLabelOpacity(LabelAccount, false);
                    break;
                case "Updates":
                    NavigationButtonsOpacity(Button_Main_Menu_Swipe, false);
                    NavigationButtonsOpacity(Button_Settings_Menu_Swipe, false);
                    NavigationButtonsOpacity(Button_Custom_Menu_Swipe, false);
                    NavigationButtonsOpacity(Button_Network_Menu_Swipe, false);
                    NavigationButtonsOpacity(Button_Plugins_Menu_Swipe, true);
                    AccountLabelOpacity(LabelAccount, false);
                    break;
                case "Account":
                    NavigationButtonsOpacity(Button_Main_Menu_Swipe, false);
                    NavigationButtonsOpacity(Button_Settings_Menu_Swipe, false);
                    NavigationButtonsOpacity(Button_Custom_Menu_Swipe, false);
                    NavigationButtonsOpacity(Button_Network_Menu_Swipe, false);
                    NavigationButtonsOpacity(Button_Plugins_Menu_Swipe, false);
                    AccountLabelOpacity(LabelAccount, true);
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

            ScrollBorder();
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
            if (isFlipped) FoldingAnimation();

            else OpeningAnimation();
        }

        private void OpeningAnimation()
        {
            isFlipped = !isFlipped;

            Constellation.DefaultOpacityAnimation(1, 0);
            Constellation.Visibility = Visibility.Hidden;
            LeftSide.DefaultWidthAnimation(50, 219);
            Button_Menu_Flip.DefaultWidthAnimation(50, 219);
            ScrollMenuButtonImage.DefaultMarginAnimation(new Thickness(0, 0, 0, 0), new Thickness(0, 0, 170, 0));
            ScrollMenuButtonImage.DefaultAngleAnimation(180);

            CanvasAnimation(219);
        }

        private void FoldingAnimation()
        {
            isFlipped = !isFlipped;

            Constellation.DefaultOpacityAnimation(0, 1);
            Constellation.Visibility = Visibility.Visible;
            LeftSide.DefaultWidthAnimation(219, 50);
            Button_Menu_Flip.DefaultWidthAnimation(219, 50);
            ScrollMenuButtonImage.DefaultMarginAnimation(new Thickness(0, 0, 170, 0), new Thickness(0, 0, 0, 0));
            ScrollMenuButtonImage.DefaultAngleAnimation(0);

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
            => BorderForAccount.DefaultWidthAnimation(177);

        private void AccountButton_MouseLeave(object sender, MouseEventArgs e)
            => BorderForAccount.DefaultWidthAnimation(50);



        public void AnimationMainWindowOpacity(bool isOpen)
        {
            if (isOpen)
            {
                Border_Main.DefaultOpacityAnimation(AppState.WindowOpacity);
                Border_Add.DefaultOpacityAnimation(AppState.WindowOpacity);
            }

            else
            {
                Border_Main.DefaultOpacityAnimation(0);
                Border_Add.DefaultOpacityAnimation(0);
            }
        }

        private void SwitchButtonForSettings_Click(object sender, RoutedEventArgs e)
        {
            if (MainFrame.Content is SettingsPage)
            {
                CircleSettingsPage.DefaultOpacityAnimation(1, 0.5);
                MainFrame.DefaultOpacityAnimation(0.5, 1);
                CircleSettingsPageAdd.DefaultOpacityAnimation(0.5, 1);

                MainFrame.Navigate(new SettingsPageAdd());
            }

            else
            {
                CircleSettingsPage.DefaultOpacityAnimation(0.5, 1);
                MainFrame.DefaultOpacityAnimation(0.5, 1);
                CircleSettingsPageAdd.DefaultOpacityAnimation(1, 0.5);

                MainFrame.Navigate(new SettingsPage());
            }
        }
    }
}