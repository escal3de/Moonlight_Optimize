using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Moonlight_Optimize.Pages.Plugins.PluginsExtension
{
    /// <summary>
    /// Логика взаимодействия для Crossair.xaml
    /// </summary>
    public partial class Crossair : Window, IDisposable
    {
        public Crossair()
        {
            InitializeComponent();
            Topmost = true;
        }

        public void Dispose()
        {
            if (Application.Current.MainWindow is MainWindow mainWindow && !mainWindow.IsActive)
            {
                mainWindow.Closed += MainWindow_Closed;
            }
        }

        private void MainWindow_Closed(object? sender, EventArgs e)
        {
            Close();
        }

        protected override void OnClosed(EventArgs e)
        {
            if (Application.Current.MainWindow is MainWindow mainWindow && !mainWindow.IsActive)
            {
                mainWindow.Closed -= MainWindow_Closed;
            }

            base.OnClosed(e);
        }
    }
}
