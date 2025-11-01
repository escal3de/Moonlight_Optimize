using Moonlight_Optimize.DialogBoxes;
using Moonlight_Optimize.Pages.Plugins.PluginsExtension;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Moonlight_Optimize.Pages.Plugins
{
    /// <summary>
    /// Логика взаимодействия для PluginsPage.xaml
    /// </summary>
    public partial class PluginsPage : Page
    {
        public PluginsPage()
        {
            InitializeComponent();

            if (Application.Current.MainWindow is MainWindow mainWindow)
            {
                mainWindow.BorderAdd_Button.Click -= BorderAddButton_Handler;
                mainWindow.BorderAdd_Button.Click += BorderAddButton_Handler;
            }
        }

        private async void AnimationBorderAdd(int fromMargin, int toMargin, int fromOpacity, int toOpacity)
        {
            if (Application.Current.MainWindow is MainWindow mainWindow)
            {
                ThicknessAnimation thicknessAnimation = new ThicknessAnimation
                {
                    From = new Thickness(fromMargin, 0, 0, 0),
                    To = new Thickness(toMargin, 0, 0, 0),
                    Duration = TimeSpan.FromSeconds(0.3),
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut },
                };

                DoubleAnimation doubleAnimation = new DoubleAnimation
                {
                    From = fromOpacity,
                    To = toOpacity,
                    Duration = TimeSpan.FromSeconds(0.5),
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut },
                };

                mainWindow.Border_Add.BeginAnimation(MarginProperty, thicknessAnimation);
                mainWindow.Border_Add.BeginAnimation(OpacityProperty, doubleAnimation);

                isActive = !isActive;
            }
        }

        bool isActive = true;
        private async void ActivateBorderAdd()
        {
            if (Application.Current.MainWindow is MainWindow mainWindow)
            {
                if (isActive)
                {
                    mainWindow.Border_Add.Visibility = Visibility.Visible;
                    AnimationBorderAdd(570, 820, 0, 1);
                }

                else
                {
                    AnimationBorderAdd(820, 570, 1, 0);
                    await Task.Delay(500);
                    mainWindow.Border_Add.Visibility = Visibility.Hidden;
                }
            }
        }

        private void ChangeInformationInBorderAdd(string imagePath, string label, string textBlock)
        {
            if (Application.Current.MainWindow is MainWindow mainWindow)
            {
                mainWindow.BorderAdd_Image.Source = new BitmapImage(new Uri(imagePath, UriKind.RelativeOrAbsolute));
                mainWindow.BorderAdd_Label.Content = label;
                mainWindow.BorderAdd_TextBlock.Text = textBlock;
            }
        }

        Button? activeButton = null;
        private void ButtonPluginCrossair_Click(object sender, RoutedEventArgs e)
        {
            ChangeInformationInBorderAdd(
                @"/Images/Plugins/Crosshair.png",
                "Прицел",
                "Данный плагин позволяет вам сделать кастомный прицел, который не повлияет на производительность.\nПоверх окон.");

            if (Application.Current.MainWindow is MainWindow mainWindow && mainWindow.Border_Add.Visibility == Visibility.Visible)
            {
                if (activeButton == ButtonPluginCrossair)
                {
                    ActivateBorderAdd();
                }
            }

            else ActivateBorderAdd();

            activeButton = ButtonPluginCrossair;
        }

        private void ButtonPluginTimeInGame_Click(object sender, RoutedEventArgs e)
        {
            ChangeInformationInBorderAdd(
                @"/Images/Plugins/Time_In_Game.png",
                "Время",
                "Показывает количество времени, проведенной в игре.\nПоверх окон.");

            if (Application.Current.MainWindow is MainWindow mainWindow && mainWindow.Border_Add.Visibility == Visibility.Visible)
            {
                if (activeButton == ButtonPluginTimeInGame)
                {
                    ActivateBorderAdd();
                }
            }

            else ActivateBorderAdd();

            activeButton = ButtonPluginTimeInGame;
        }

        private void ButtonPluginFPS_Click(object sender, RoutedEventArgs e)
        {
            ChangeInformationInBorderAdd(
                @"/Images/Plugins/FPS.png",
                "FPS",
                "Плагин, который показывает количество кадров в секунду (FPS).\nПоверх окон.");

            if (Application.Current.MainWindow is MainWindow mainWindow && mainWindow.Border_Add.Visibility == Visibility.Visible)
            {
                if (activeButton == ButtonPluginFPS)
                {
                    ActivateBorderAdd();
                }
            }

            else ActivateBorderAdd();

            activeButton = ButtonPluginFPS;
        }

        private void ButtonPluginPerfomance_Click(object sender, RoutedEventArgs e)
        {
            ChangeInformationInBorderAdd(
                @"/Images/Plugins/Perfomance.png",
                "Показатели",
                "Плагин, показывающий нагрузку и показатели системы (CPU, GPU).\nПоверх окон.");

            if (Application.Current.MainWindow is MainWindow mainWindow && mainWindow.Border_Add.Visibility == Visibility.Visible)
            {
                if (activeButton == ButtonPluginPerfomance)
                {
                    ActivateBorderAdd();
                }
            }

            else ActivateBorderAdd();

            activeButton = ButtonPluginPerfomance;
        }

        bool pluginIsActive = false;
        private void BorderAddButton_Handler(object sender, RoutedEventArgs e)
        {
            if (Application.Current.MainWindow is MainWindow mainWindow)
            {
                if (activeButton == ButtonPluginCrossair)
                {
                    using (var crossair = new Crossair())
                    {
                        if (!pluginIsActive)
                        {
                            crossair.Show();
                        }

                        else crossair.Close();
                    }
                }

                else
                {
                    new ErrorDialog("Такой кнопки нетку").ShowDialog();
                }

                mainWindow.BorderAdd_Button.Content = "ОТКЛЮЧИТЬ";
                pluginIsActive = !pluginIsActive;
            }
        }
    }
}
