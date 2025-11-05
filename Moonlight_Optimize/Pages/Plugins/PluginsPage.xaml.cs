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
    public class SetContetButtonsArgs : EventArgs
    {
        private string newContent { get; set; }

        public SetContetButtonsArgs(string newContent)
        {
            this.newContent = newContent;
        }
    }

    /// <summary>
    /// Логика взаимодействия для PluginsPage.xaml
    /// </summary>
    public partial class PluginsPage : Page
    {
        public event EventHandler<SetContetButtonsArgs> ContentHandler;

        public PluginsPage()
        {
            InitializeComponent();

            if (Application.Current.MainWindow is MainWindow mainWindow)
            {
                mainWindow.BorderAdd_ButtonTurn.Click -= BorderAddButton_Handler;
                mainWindow.BorderAdd_ButtonTurn.Click += BorderAddButton_Handler;
            }

            ContentHandler += SetContentButtons;
        }

        private void SetContentButtons(object sender, SetContetButtonsArgs e)
        {
            if (Application.Current.MainWindow is MainWindow mainWindow)
            {
                if (activeButton == ButtonPluginCrossair)
                {
                    AppState.PluginsButtonTurnContent = AppState.CrossairIsActive ? "ОТКЛЮЧИТЬ" : "ВКЛЮЧИТЬ";
                }

                else if (activeButton == ButtonPluginFPS)
                {
                    AppState.PluginsButtonTurnContent = AppState.FpsIsActive ? "ОТКЛЮЧИТЬ" : "ВКЛЮЧИТЬ";
                }

                else
                {
                    AppState.PluginsButtonTurnContent = "ВКЛЮЧИТЬ";
                }

                mainWindow.BorderAdd_ButtonTurn.Content = AppState.PluginsButtonTurnContent;
            }
        }

        bool isActive = true;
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

        private async void ChangeInformationInBorderAdd(Button button, string imagePath, string label, string textBlock)
        {
            if (Application.Current.MainWindow is MainWindow mainWindow)
            {
                mainWindow.BorderAdd_Image.Source = new BitmapImage(new Uri(imagePath, UriKind.RelativeOrAbsolute));
                mainWindow.BorderAdd_Label.Content = label;
                mainWindow.BorderAdd_TextBlock.Text = textBlock;

                if (mainWindow.Border_Add.Visibility != Visibility.Visible || activeButton == button)
                {
                    ActivateBorderAdd();
                }

                activeButton = button;
                ContentHandler?.Invoke(this, new SetContetButtonsArgs(""));
            }
        }

        Button? activeButton = null;
        private void ButtonPluginCrossair_Click(object sender, RoutedEventArgs e)
        {
            ChangeInformationInBorderAdd(
                ButtonPluginCrossair,
                @"/Images/Plugins/Crosshair.png",
                "Прицел",
                "Данный плагин позволяет вам сделать кастомный прицел, который не повлияет на производительность.\nПоверх окон.");
        }

        private void ButtonPluginTimeInGame_Click(object sender, RoutedEventArgs e)
        {
            ChangeInformationInBorderAdd(
                ButtonPluginTimeInGame,
                @"/Images/Plugins/Time_In_Game.png",
                "Время",
                "Показывает количество времени, проведенной в игре.\nПоверх окон.");
        }

        private void ButtonPluginFPS_Click(object sender, RoutedEventArgs e)
        {
            ChangeInformationInBorderAdd(
                ButtonPluginFPS,
                @"/Images/Plugins/FPS.png",
                "FPS",
                "Плагин, который показывает количество кадров в секунду (FPS).\nПоверх окон.");
        }

        private void ButtonPluginPerfomance_Click(object sender, RoutedEventArgs e)
        {
            ChangeInformationInBorderAdd(
                ButtonPluginPerfomance,
                @"/Images/Plugins/Perfomance.png",
                "Показатели",
                "Плагин, показывающий нагрузку и показатели системы (CPU, GPU).\nПоверх окон.");
        }

        private void BorderAddButton_Handler(object sender, RoutedEventArgs e)
        {
            if (Application.Current.MainWindow is MainWindow mainWindow)
            {
                if (activeButton == ButtonPluginCrossair)
                {
                    if (!AppState.CrossairIsActive)
                    {
                        mainWindow.Closed += (sender, e) =>
                        {
                            AppState.CrossairInstance?.Close();
                        };

                        AppState.CrossairInstance = new Crossair();
                        AppState.CrossairInstance.Show();
                        AppState.CrossairIsActive = true;
                        AppState.PluginsButtonTurnContent = "ОТКЛЮЧИТЬ";
                    }

                    else
                    {
                        AppState.CrossairInstance?.Close();
                        AppState.CrossairIsActive = false;
                        AppState.PluginsButtonTurnContent = "ВКЛЮЧИТЬ";
                    }
                }

                else if (activeButton == ButtonPluginFPS)
                {
                    if (!AppState.FpsIsActive)
                    {
                        mainWindow.Closed += (sender, e) =>
                        {
                            AppState.FpsInstance?.Close();
                        };

                        AppState.FpsInstance = new FPS();
                        AppState.FpsInstance.Show();
                        AppState.FpsIsActive = true;
                        AppState.PluginsButtonTurnContent = "ОТКЛЮЧИТЬ";
                    }

                    else
                    {
                        AppState.FpsInstance?.Close();
                        AppState.FpsIsActive = false;
                        AppState.PluginsButtonTurnContent = "ВКЛЮЧИТЬ";
                    }
                }

                else
                {
                    new ErrorDialog("Такой кнопки нету").ShowDialog();
                    AppState.PluginsButtonTurnContent = "ВКЛЮЧИТЬ";
                }

                mainWindow.BorderAdd_ButtonTurn.Content = AppState.PluginsButtonTurnContent;
            }
        }
    }
}
