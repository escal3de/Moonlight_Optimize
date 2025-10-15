using Moonlight_Optimize.Tools;
using System;
using System.Windows;
using System.Windows.Input;

namespace Moonlight_Optimize.DialogBoxes
{
    /// <summary>
    /// Логика взаимодействия для ErrorDialog.xaml
    /// </summary>
    public partial class InfoDialog : Window
    {
        public InfoDialog(string text)
        {
            InitializeComponent();
            InfoTextBlock.Text = $"Описание: {text}";
        }

        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e) => DragMove();

        private void CloseButton_Click(object sender, RoutedEventArgs e) => Close();

        private void PlayButtonSound(object sender, RoutedEventArgs e)
        {
            new PlayButtonSound(@"Sound\Click.wav").Play();
        }
    }
}
