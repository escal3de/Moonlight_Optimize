using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Media.Animation;

namespace Moonlight_Optimize.Animations
{
    public static class MarginAnimation
    {
        public static void DefaultMarginAnimation(this FrameworkElement element, Thickness thicknessTo)
        {
            ThicknessAnimation animation = new ThicknessAnimation
            {
                To = thicknessTo,
                Duration = TimeSpan.FromSeconds(0.3),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut },
            };

            element.BeginAnimation(FrameworkElement.MarginProperty, animation);
        }

        public static void DefaultMarginAnimation(this FrameworkElement element, Thickness thicknessFrom, Thickness thicknessTo)
        {
            ThicknessAnimation animation = new ThicknessAnimation
            {
                From = thicknessFrom,
                To = thicknessTo,
                Duration = TimeSpan.FromSeconds(0.3),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut },
            };

            element.BeginAnimation(FrameworkElement.MarginProperty, animation);
        }
    }
}
