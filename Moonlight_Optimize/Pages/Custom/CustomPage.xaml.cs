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
            ChangeTheme(mainColor: "#540797", additionalColor: "#450082", 
                        textColor: "#FFFFFF", specialColor: "#540797", gameBorderColor: "#80500096",
                        firstGradientColor: "#3B016E", secondGradientColor: "#000000");

            if (Application.Current.MainWindow is MainWindow mainWindow)
            {
                mainWindow.Constellation.Source = new BitmapImage(new Uri("Images/Decorations/Constellation.png", UriKind.Relative));
            }
        }

        private void BlockAutumnButton_Click(object sender, RoutedEventArgs e)
        {
            ChangeTheme(mainColor: "#74440D", additionalColor: "#462807", 
                        textColor: "#333333", specialColor: "#6B4315", gameBorderColor: "#7F74440D",
                        firstGradientColor: "#A36926", secondGradientColor: "#363636");

            if (Application.Current.MainWindow is MainWindow mainWindow)
            {
                mainWindow.Constellation.Source = new BitmapImage(new Uri("Images/Decorations/Leaffall.png", UriKind.Relative));
            }
        }

        private void BlockSpringButton_Click(object sender, RoutedEventArgs e)
        {
            ChangeTheme(mainColor: "#5AAD1B", additionalColor: "#3A730F", 
                        textColor: "#3A730F", specialColor: "#4AAA00", gameBorderColor: "#7F363636",
                        firstGradientColor: "#6FFF00", secondGradientColor: "#FFFFFF");

            if (Application.Current.MainWindow is MainWindow mainWindow)
            {
                mainWindow.Constellation.Source = new BitmapImage(new Uri("Images/Decorations/Springfall.png", UriKind.Relative));
            }
        }

        private void BlockWinterButton_Click(object sender, RoutedEventArgs e)
        {
            ChangeTheme(mainColor: "#363636", additionalColor: "#424242",
                        textColor: "#333333", specialColor: "#242323", gameBorderColor: "#7F363636",
                        firstGradientColor: "#FFFFFF", secondGradientColor: "#363636");

            if (Application.Current.MainWindow is MainWindow mainWindow)
            {
                mainWindow.Constellation.Source = new BitmapImage(new Uri("Images/Decorations/Snowflakes.png", UriKind.Relative));
            }
        }

        private void ChangeTheme(string mainColor, string additionalColor, string textColor,
            string specialColor, string gameBorderColor, string firstGradientColor, string secondGradientColor)
        {
            var main = (Color)ColorConverter.ConvertFromString(mainColor);
            var additional = (Color)ColorConverter.ConvertFromString(additionalColor);
            var text = (Color)ColorConverter.ConvertFromString(textColor);
            var special = (Color)ColorConverter.ConvertFromString(specialColor);
            var gameBorder = (Color)ColorConverter.ConvertFromString(gameBorderColor);
            var first = (Color)ColorConverter.ConvertFromString(firstGradientColor);
            var second = (Color)ColorConverter.ConvertFromString(secondGradientColor);

            Application.Current.Resources["MainColor"] = new SolidColorBrush(main);
            Application.Current.Resources["AdditionalColor"] = new SolidColorBrush(additional);
            Application.Current.Resources["TextColor"] = new SolidColorBrush(text);
            Application.Current.Resources["GameBorderColor"] = new SolidColorBrush(gameBorder);
            Application.Current.Resources["SpecialColor"] = special;
            Application.Current.Resources["GradientFirstColor"] = first;
            Application.Current.Resources["GradientSecondColor"] = second;
        }
    }
}
