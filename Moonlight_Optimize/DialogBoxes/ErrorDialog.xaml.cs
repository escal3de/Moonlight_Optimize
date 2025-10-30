using Moonlight_Optimize.Tools;
using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Animation;

namespace Moonlight_Optimize.DialogBoxes
{
    /// <summary>
    /// Логика взаимодействия для ErrorDialog.xaml
    /// </summary>
    public partial class ErrorDialog : Window
    {
        public ErrorDialog(string text)
        {
            InitializeComponent();
            AnimationMainWindowOpacity(true);
            ProblemTextBlock.Text = $"Описание: {text}";
        }

        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e) => DragMove();

        private async void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            AnimationMainWindowOpacity(false);
            await Task.Delay(300);
            Close();
        }

        private void PlayButtonSound(object sender, RoutedEventArgs e)
        {
            new PlayButtonSound(@"Sound\Click.wav").Play();
        }

        public void AnimationMainWindowOpacity(bool isOpen)
        {
            if (isOpen)
            {
                DoubleAnimation doubleAnimation = new DoubleAnimation
                {
                    From = 0,
                    To = AppState.WindowOpacity,
                    Duration = TimeSpan.FromSeconds(0.3),
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
                };

                Border_Main.BeginAnimation(OpacityProperty, doubleAnimation);
            }

            else
            {
                DoubleAnimation doubleAnimation = new DoubleAnimation
                {
                    From = AppState.WindowOpacity,
                    To = 0,
                    Duration = TimeSpan.FromSeconds(0.3),
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
                };

                Border_Main.BeginAnimation(OpacityProperty, doubleAnimation);
            }
        }
    }
}
