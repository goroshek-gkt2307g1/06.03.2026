using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace _06._03._2026
{
	public class BlueFactory : IFigureFactory
	{
		public Circle CreateCircle()
		{
			return new Circle { ColorFigure = Colors.Blue };
		}

		public Square CreateSquare()
		{
			return new Square { ColorFigure = Colors.Blue };
		}

		public Triangle CreateTriangle()
		{
			return new Triangle { ColorFigure = Colors.Blue };
		}

	}
}
