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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Moonlight_Optimize.Pages.Custom
{
    /// <summary>
    /// Логика взаимодействия для CustomPage.xaml
    /// </summary>
    public partial class CustomPage : Page
    {
        public CustomPage()
        {
            InitializeComponent();
        }

        private void BlockSummerButton_Click(object sender, RoutedEventArgs e)
        {
            BlockSummerButton.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#6FFF00"));
        }

        private void BlockAutumnButton_Click(object sender, RoutedEventArgs e)
        {
            BlockSummerButton.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#6FFF00"));
        }

        private void BlockSpringButton_Click(object sender, RoutedEventArgs e)
        {
            BlockSummerButton.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#6FFF00"));
        }

        private void BlockWinterButton_Click(object sender, RoutedEventArgs e)
        {
            BlockSummerButton.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#6FFF00"));
        }
    }
}
