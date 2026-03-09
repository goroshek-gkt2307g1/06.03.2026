using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace _06._03._2026
{
	public abstract class CircleCreator
	{
		public abstract Circle CreateCircle();
	}

	public class RedCircleCreator : CircleCreator
	{
		public override Circle CreateCircle() => new Circle{ ColorFigure = Colors.Red };
	}

	public class BlueCircleCreator : CircleCreator
	{
		public override Circle CreateCircle() => new Circle { ColorFigure = Colors.Blue};
	}
	public class GreenCircleCreator : CircleCreator
	{
		public override Circle CreateCircle() => new Circle { ColorFigure = Colors.Green};
	}
}
