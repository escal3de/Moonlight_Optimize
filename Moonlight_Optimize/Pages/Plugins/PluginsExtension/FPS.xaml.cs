using Moonlight_Optimize.Tools;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Moonlight_Optimize.Pages.Plugins.PluginsExtension
{
    /// <summary>
    /// Логика взаимодействия для FPS.xaml
    /// </summary>
    public partial class FPS : UserControl
    {
        private readonly FPSCounter _fpsCounter;

        public FPS()
        {
            InitializeComponent();

            _fpsCounter = new FPSCounter();
            _fpsCounter.FPSUpdated += OnFPSUpdated;

            CompositionTarget.Rendering += OnRendering;
        }

        private void OnRendering(object? sender, EventArgs e)
        {
            _fpsCounter.IncrementFrame();
        }

        private void OnFPSUpdated(double fps)
        {
            Dispatcher.BeginInvoke(() =>
            {
                FPS_Label.Content = Convert.ToInt32(fps);
            });
        }
    }
}
