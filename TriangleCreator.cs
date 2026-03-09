using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace _06._03._2026
{
	public abstract class TriangleCreator
	{
		public abstract Triangle CreateTriangle();
	}

	public class RedTriangleCreator : TriangleCreator
	{
		public override Triangle CreateTriangle() => new Triangle { ColorFigure = Colors.Red};
	}

	public class BlueTriangleCreator : TriangleCreator
	{
		public override Triangle CreateTriangle() => new Triangle { ColorFigure = Colors.Blue};
	}
	public class GreenTriangleCreator : TriangleCreator
	{
		public override Triangle CreateTriangle() => new Triangle { ColorFigure = Colors.Green };
	}
}
