using Moonlight_Optimize.DialogBoxes;
using Moonlight_Optimize.Games;
using Moonlight_Optimize.Tools;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;

namespace Moonlight_Optimize.Pages
{
    public partial class MainPage : Page
    {
        public MainPage()
        {
            InitializeComponent();

            List<Button> buttons = new List<Button>
            {
                CreateGameButton("CS", new BitmapImage(new Uri("/Images/Games/CS_2_Logo.png", UriKind.Relative))),
                CreateGameButton("Fortnite", new BitmapImage(new Uri("/Images/Games/Fortnite_Logo.png", UriKind.Relative))),
                CreateGameButton("GTA", new BitmapImage(new Uri("/Images/Games/GTA_5_Logo.png", UriKind.Relative))),
                CreateGameButton("Valorant", new BitmapImage(new Uri("/Images/Games/Valorant_Logo.png", UriKind.Relative))),
                CreateGameButton("Squad", new BitmapImage(new Uri("/Images/Games/Squad_Logo.png", UriKind.Relative))),
                CreateGameButton("Cyberpunk", new BitmapImage(new Uri("/Images/Games/Cyberpunk_Logo.png", UriKind.Relative))),
                CreateGameButton("Cyberpunk")
            };

            OverflowGrid(buttons); // добавить еще дистинкт, чтобы оставлять только универсальные игры
        }

        private Button CreateGameButton(string gameId, ImageSource? imagePath = null)
        {
            Button button = new Button
            {
                Name = $"ButtonGame_{gameId}",
                Tag = gameId,
                Width = 140,
                Height = 140,
                Background = new SolidColorBrush(Colors.Transparent),
                BorderThickness = new Thickness(0),
                Cursor = Cursors.Hand,
                Style = (Style)FindResource("NoHoverButton"),
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(5)
            };
            button.Click += ButtonGame_Click;

            Style borderStyle = new Style(typeof(Border));
            borderStyle.Setters.Add(new Setter(Border.CornerRadiusProperty, new CornerRadius(15)));

            button.Resources.Add(typeof(Border), borderStyle);

            Border border = new Border
            {
                Height = 140,
                Width = 140,
                CornerRadius = new CornerRadius(15)
            };

            Image image = new Image
            {
                Source = imagePath,
                Width = 100,
                Height = 100
            };

            LinearGradientBrush gradient = new LinearGradientBrush
            {
                EndPoint = new Point(1, 1),
                StartPoint = new Point(0.2, 0)
            };

            DropShadowEffect shadow = new DropShadowEffect
            {
                Color = Colors.Black,
                BlurRadius = 7,
                ShadowDepth = 0,
                Opacity = 0.5
            };

            gradient.GradientStops.Add(new GradientStop((Color)FindResource("GradientFirstColor"), 0));
            gradient.GradientStops.Add(new GradientStop((Color)FindResource("GradientSecondColor"), 1));

            button.Background = gradient;
            button.Content = border;
            button.Effect = shadow;
            border.Child = image;

            return button;
        }

        private void OverflowGrid(List<Button> gameButtons)
        {
            GamesGrid.Children.Clear();

            int buttonsAmount = gameButtons.Count;
            int columns = 3;
            int rows = (int)Math.Ceiling(buttonsAmount / (double)columns);

            GamesGrid.RowDefinitions.Clear();
            for (int i = 0; i < rows; i++)
            {
                GamesGrid.RowDefinitions.Add(new RowDefinition
                {
                    Height = GridLength.Auto
                });
            }

            for (int i = 0; i < gameButtons.Count; i++)
            {
                int row = i / columns;
                int column = i % columns;

                Grid.SetRow(gameButtons[i], row);
                Grid.SetColumn(gameButtons[i], column);

                GamesGrid.Children.Add(gameButtons[i]);
            }
        }

        private void ButtonGame_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button)
            {
                string gameId = button.Tag as string;

                switch (gameId)
                {
                    case "CS": AppState.ChoicedGame = new Game("CS", AppState.OptimizeVariable); break;
                    case "Fortnite": AppState.ChoicedGame = new Game("Fortnite", AppState.OptimizeVariable); break;
                    case "GTA": AppState.ChoicedGame = new Game("GTA", AppState.OptimizeVariable); break;
                    case "Valorant": AppState.ChoicedGame = new Game("Valorant", AppState.OptimizeVariable); break;
                    case "Squad": AppState.ChoicedGame = new Game("Squad", AppState.OptimizeVariable); break;
                    case "Cyberpunk": AppState.ChoicedGame = new Game("Cyberpunk", AppState.OptimizeVariable); break;
                    default: new ErrorDialog("Игра не обнаружена").Show(); break;
                }
            }
        }
    }
}
