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
    public partial class FPS : Window
    {
        [DllImport("user32.dll")]
        static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

        [DllImport("user32.dll")]
        static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll")]
        static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

        private const int GWL_EXSTYLE = -20;
        private const int WS_EX_TRANSPARENT = 0x00000020;
        private const int WS_EX_LAYERED = 0x00080000;
        private const int WS_EX_TOOLWINDOW = 0x00000080;
        private static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
        private const uint SWP_NOSIZE = 0x0001;
        private const uint SWP_NOMOVE = 0x0002;

        private readonly FPSCounter _fpsCounter;

        public FPS()
        {
            InitializeComponent();
            SetPosition();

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

        private void SetPosition()
        {
            double screenWidth = SystemParameters.WorkArea.Width;
            double screenHeight = SystemParameters.WorkArea.Height;

            Left = screenWidth - Width;
            Top = 0;
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);

            var helper = new WindowInteropHelper(this);
            var handle = helper.Handle;

            int style = GetWindowLong(handle, GWL_EXSTYLE);
            style |= WS_EX_LAYERED | WS_EX_TRANSPARENT | WS_EX_TOOLWINDOW;
            SetWindowLong(handle, GWL_EXSTYLE, style);

            SetWindowPos(handle, HWND_TOPMOST, 0, 0, 0, 0, SWP_NOSIZE | SWP_NOMOVE);
        }

        protected override void OnClosed(EventArgs e)
        {
            _fpsCounter?.Dispose();
            CompositionTarget.Rendering -= OnRendering;
            base.OnClosed(e);
        }
    }
}
