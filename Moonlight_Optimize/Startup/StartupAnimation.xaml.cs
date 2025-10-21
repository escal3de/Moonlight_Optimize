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
using System.Windows.Shapes;

namespace Moonlight_Optimize.Startup
{
    /// <summary>
    /// Логика взаимодействия для StartupAnimation.xaml
    /// </summary>
    public partial class StartupAnimation : Window
    {
        public StartupAnimation()
        {
            InitializeComponent();
            StartAnimation();
        }

        private void StartAnimation()
        {
            OpacityAnimation();
            AnimateCanvasOpen(CanvasLeft, -400);
            AnimateCanvasOpen(CanvasRight, 400);
            AnimateMoon();
        }

        private void OpacityAnimation(double delay = 0.5)
        {
            DoubleAnimation opacityAnimation = new DoubleAnimation
            {
                From = 0,
                To = 1,
                Duration = TimeSpan.FromSeconds(1),
                BeginTime = TimeSpan.FromSeconds(delay),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut },
            };

            WindowX.BeginAnimation(OpacityProperty, opacityAnimation);
        }

        private void AnimateCanvasOpen(Canvas canvas, double translateX, double delay = 0.5)
        {
            if (canvas.RenderTransform is not TranslateTransform)
            {
                canvas.RenderTransform = new TranslateTransform();
            }

            DoubleAnimation animation = new DoubleAnimation
            {
                To = translateX,
                Duration = TimeSpan.FromSeconds(0.9),
                BeginTime = TimeSpan.FromSeconds(delay),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };

            canvas.RenderTransform.BeginAnimation(TranslateTransform.XProperty, animation);
        }

        private void AnimateMoon(double delay = 1)
        {
            DoubleAnimation doubleAnimation = new DoubleAnimation
            {
                To = 200,
                BeginTime = TimeSpan.FromSeconds(delay),
                Duration = TimeSpan.FromSeconds(0.5),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn }
            };

            Moon.BeginAnimation(Canvas.TopProperty, doubleAnimation);

            AnimateMoonRotate();
        }

        private void AnimateMoonRotate(double delay = 0.5)
        {
            DoubleAnimation rotateAnimation = new DoubleAnimation
            {
                To = 360,
                BeginTime = TimeSpan.FromSeconds(delay + 0.3),
                Duration = TimeSpan.FromSeconds(0.7),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn }
            };

            var rotateTransform = (Moon.RenderTransform as TransformGroup)?.Children[2] as RotateTransform;
            rotateTransform?.BeginAnimation(RotateTransform.AngleProperty, rotateAnimation);

        }
    }
}
