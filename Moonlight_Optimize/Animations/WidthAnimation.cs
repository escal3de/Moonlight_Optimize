using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Media.Animation;

namespace Moonlight_Optimize.Animations
{
    public static class WidthAnimation
    {
        public static void DefaultWidthAnimation(this FrameworkElement element, int to)
        {
            DoubleAnimation animation = new DoubleAnimation
            {
                To = to,
                Duration = TimeSpan.FromSeconds(0.3),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };

            element.BeginAnimation(FrameworkElement.WidthProperty, animation);
        }

        public static void DefaultWidthAnimation(this FrameworkElement element, int from, int to)
        {
            DoubleAnimation animation = new DoubleAnimation
            {
                From = from,
                To = to,
                Duration = TimeSpan.FromSeconds(0.3),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };

            element.BeginAnimation(FrameworkElement.WidthProperty, animation);
        }
    }
}
