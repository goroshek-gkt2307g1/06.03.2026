using System.Windows;
using System.Windows.Controls;

namespace _06._03._2026
{
	public partial class MainWindow : Window
	{
		private CircleCreator _circleCreator;
		private SquareCreator _squareCreator;
		private TriangleCreator _triangleCreator;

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
					_circleCreator = new RedCircleCreator();
					_squareCreator = new RedSquareCreator();
					_triangleCreator = new RedTriangleCreator();
					break;

				case "Синий":
					_circleCreator = new BlueCircleCreator();
					_squareCreator = new BlueSquareCreator();
					_triangleCreator = new BlueTriangleCreator();
					break;

				case "Зеленый":
					_circleCreator = new GreenCircleCreator();
					_squareCreator = new GreenSquareCreator();
					_triangleCreator = new GreenTriangleCreator();
					break;

				default:
					return;
			}

			ClearFigures();
			CreateAndShowFigures();
		}

		private void CreateAndShowFigures()
		{
			if (_circleCreator == null || _squareCreator == null || _triangleCreator == null)
				return;
			else
			{

				Circle circle = _circleCreator.CreateCircle();
				Square square = _squareCreator.CreateSquare();
				Triangle triangle = _triangleCreator.CreateTriangle();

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