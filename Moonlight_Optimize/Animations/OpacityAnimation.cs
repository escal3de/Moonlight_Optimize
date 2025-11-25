using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Media.Animation;

namespace Moonlight_Optimize.Animations
{
    public static class OpacityAnimation
    {
        public static void DefaultOpacityAnimation(this FrameworkElement element, double to)
        {
            DoubleAnimation animation = new DoubleAnimation
            {
                To = to,
                Duration = TimeSpan.FromSeconds(0.5),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };

            element.BeginAnimation(FrameworkElement.OpacityProperty, animation);
        }

        public static void DefaultOpacityAnimation(this FrameworkElement element, double from, double to)
        {
            DoubleAnimation animation = new DoubleAnimation
            {
                From = from,
                To = to,
                Duration = TimeSpan.FromSeconds(0.5),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };

            element.BeginAnimation(FrameworkElement.OpacityProperty, animation);
        }
    }
}
