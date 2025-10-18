using Moonlight_Optimize.Tools;
using System.Configuration;
using System.Data;
using System.Windows;

namespace Moonlight_Optimize
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private void PlayButtonSound(object sender, RoutedEventArgs e)
        {
            using (var soundPlayer = new PlayButtonSound(@"Sound\Click.wav"))
            {
                soundPlayer.Play();
            }
        }
    }
}
