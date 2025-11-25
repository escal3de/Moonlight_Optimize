using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Media.Animation;
using System.Windows.Controls;

namespace Moonlight_Optimize.Animations
{
    public static class BorderAnimation
    {
        public static async void BorderAddAnimation(this FrameworkElement element, int fromMargin, int toMargin, int fromOpacity, int toOpacity)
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

                element.BeginAnimation(FrameworkElement.MarginProperty, thicknessAnimation);
                element.BeginAnimation(FrameworkElement.OpacityProperty, doubleAnimation);

                AppState.BorderAddIsActive = !AppState.BorderAddIsActive;
            }
        }
    }
}
