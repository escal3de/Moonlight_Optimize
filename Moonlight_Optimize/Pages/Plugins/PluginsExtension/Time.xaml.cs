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
    /// Логика взаимодействия для Time.xaml
    /// </summary>
    public partial class Time : Window
    {
        public Time()
        {
            InitializeComponent();

            CompositionTarget.Rendering += CompositionTarget_Rendering;
        }

        private void CompositionTarget_Rendering(object? sender, EventArgs e)
        {
            throw new NotImplementedException();
        }
    }
}
