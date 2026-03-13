using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace _06._03._2026
{
	public class RedFactory : IFigureFactory
	{
		public Circle CreateCircle()
		{
			return new Circle { ColorFigure = Colors.Red };
		}

		public Square CreateSquare()
		{
			return new Square { ColorFigure = Colors.Red };
		}

		public Triangle CreateTriangle()
		{
			return new Triangle { ColorFigure = Colors.Red };
		}

	}
}
