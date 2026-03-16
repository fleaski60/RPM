using laba3;
using System.Windows;
using System.Windows.Controls;

namespace laba3
{
    public partial class MainWindow : Window
    {
        private IFigureFactory currentFactory;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void ColorSelector_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (FiguresPanel == null) return;

            var selectedItem = (ComboBoxItem)ColorSelector.SelectedItem;
            string colorName = selectedItem.Content.ToString();

            switch (colorName)
            {
                case "Красный":
                    currentFactory = new RedFactory();
                    break;
                case "Синий":
                    currentFactory = new BlueFactory();
                    break;
                case "Зелёный":
                    currentFactory = new GreenFactory();
                    break;
                default:
                    return;
            }

            DrawFigures();
        }

        private void DrawFigures()
        {
            FiguresPanel.Children.Clear();

            FiguresPanel.Children.Add(currentFactory.CreateCircle().CreateUIElement());
            FiguresPanel.Children.Add(currentFactory.CreateSquare().CreateUIElement());
            FiguresPanel.Children.Add(currentFactory.CreateTriangle().CreateUIElement());
        }
    }
}