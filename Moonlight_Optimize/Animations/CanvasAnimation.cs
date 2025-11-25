using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;

namespace Moonlight_Optimize.Animations
{
    public static class CanvasAnimation
    {
        public static void DefaultCanvasAnimation(this FrameworkElement element, 
            Thickness thicknessFrom, Thickness thicknessTo, double opacityFrom, double opacityTo)
        {
            ThicknessAnimation thicknessAnimation = new ThicknessAnimation
            {
                From = thicknessFrom,
                To = thicknessTo,
                Duration = TimeSpan.FromSeconds(0.3),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut },
            };

            DoubleAnimation doubleAnimation = new DoubleAnimation
            {
                From = opacityFrom,
                To = opacityTo,
                Duration = TimeSpan.FromSeconds(0.3),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut },
            };

            element.BeginAnimation(FrameworkElement.MarginProperty, thicknessAnimation);
            element.BeginAnimation(FrameworkElement.OpacityProperty, doubleAnimation);
        }
    }
}
