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
    /// Логика взаимодействия для CustomPageButtons.xaml
    /// </summary>
    public partial class CustomPageButtons : Page
    {
        public CustomPageButtons()
        {
            InitializeComponent();
        }

        private void CustomButton_Click(object sender, RoutedEventArgs e) { }
        private void ExportProfileButton_Click(object sender, RoutedEventArgs e) { }
        private void SettingsClaimButton_Click(object sender, RoutedEventArgs e) { }
        private void SettingsUnclaimButton_Click(object sender, RoutedEventArgs e) { }
    }
}
