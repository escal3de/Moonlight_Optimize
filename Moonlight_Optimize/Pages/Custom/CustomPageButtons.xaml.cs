using Moonlight_Optimize.Animations;
using Moonlight_Optimize.DialogBoxes;
using System;
using System.Collections.Generic;
using System.Diagnostics;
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

        private void CustomButton_Click(object sender, RoutedEventArgs e)
        {
            if (Application.Current.MainWindow is MainWindow mainWindow)
            {
                mainWindow.Border_Main.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1A000000"));
                mainWindow.Border_Add_Border.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1A000000"));
            }
        }
        private void ExportProfileButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string path = @"C:\Users\Stase\source\repos\Moonlight_Optimize\Moonlight_Optimize\Saves";
                Process.Start("explorer.exe", path);
            }

            catch (Exception ex)
            {
                new ErrorDialog($"Произошла нрепредвиденная ошибка: {ex.Message}").ShowDialog();
                return;
            }
        }
        private void SettingsClaimButton_Click(object sender, RoutedEventArgs e) { }
        private void SettingsUnclaimButton_Click(object sender, RoutedEventArgs e) { }
    }
}
