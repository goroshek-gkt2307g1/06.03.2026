using System.Windows;
using System.Windows.Controls;

namespace _06._03._2026
{

	public interface IFigureFactory
	{
		Circle CreateCircle();
		Square CreateSquare();
		Triangle CreateTriangle();
	}

	public partial class MainWindow : Window
	{
		private IFigureFactory currentFactory;

		public MainWindow()
		{
			InitializeComponent();
		}

		private void ColorComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			ComboBoxItem selectedItem = ColorComboBox.SelectedItem as ComboBoxItem;

			if (selectedItem == null) return;

			string colorName = selectedItem.Content.ToString();

			switch (colorName)
			{
				case "Красный":
					currentFactory = new RedFactory();
					break;

				case "Синий":
					currentFactory = new BlueFactory();
					break;

				case "Зеленый":
					currentFactory = new GreenFactory();
					break;

				default:
					return;
			}

			ClearFigures();
			CreateAndShowFigures();
		}

		private void CreateAndShowFigures()
		{
			if (currentFactory == null)
				return;
			else
			{

				Circle circle = currentFactory.CreateCircle();
				Square square = currentFactory.CreateSquare();
				Triangle triangle = currentFactory.CreateTriangle();

				UIElement circleElement = circle.CreateUIElement();
				UIElement squareElement = square.CreateUIElement();
				UIElement triangleElement = triangle.CreateUIElement();

				FiguresPanel.Children.Add(circleElement);
				FiguresPanel.Children.Add(squareElement);
				FiguresPanel.Children.Add(triangleElement);
			}
		}

		private void ClearFigures()
		{
			if (FiguresPanel != null)
			{
				FiguresPanel.Children.Clear();
			}
		}
	}
}