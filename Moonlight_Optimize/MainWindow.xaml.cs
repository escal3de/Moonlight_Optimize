using Moonlight_Optimize.DialogBoxes;
using Moonlight_Optimize.Games;
using Moonlight_Optimize.Pages;
using Moonlight_Optimize.Tools;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Animation;
using System.Windows.Navigation;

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