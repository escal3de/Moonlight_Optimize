using System;
using System.Windows.Input;
using System.Windows;

namespace Moonlight_Optimize.DialogBoxes
{
    /// <summary>
    /// Логика взаимодействия для ErrorDialog.xaml
    /// </summary>
    public partial class ErrorDialog : Window
    {
        public ErrorDialog(string text)
        {
            InitializeComponent();
            ProblemLabel.Content = $"Описание: {text}";
        }

        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e) => DragMove();

        private void CloseButton_Click(object sender, RoutedEventArgs e) => Hide();
    }
}
