using Moonlight_Optimize.DialogBoxes;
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

namespace Moonlight_Optimize.Pages.Main
{
    /// <summary>
    /// Логика взаимодействия для MainPageButtons.xaml
    /// </summary>
    public partial class MainPageButtons : Page
    {
        public MainPageButtons()
        {
            InitializeComponent();
        }

        private void AddProfileButton_Click(object sender, RoutedEventArgs e) { }

        private void OptimizeButton_Click(object sender, RoutedEventArgs e)
        {
            if (AppState.ChoicedGame != null)
            {
                var choiceDialog = new ChoiceDialog();
                choiceDialog.ShowDialog();
            }

            else
            {
                var errorDialog = new ErrorDialog("Выберите игру.");
                errorDialog.ShowDialog();
            }
        }
    }
}
