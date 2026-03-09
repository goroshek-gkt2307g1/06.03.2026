using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace _06._03._2026
{
	public abstract class SquareCreator
	{
		public abstract Square CreateSquare();
	}

	public class RedSquareCreator : SquareCreator
	{
		public override Square CreateSquare() => new Square { ColorFigure = Colors.Red};
	}

	public class BlueSquareCreator : SquareCreator
	{
		public override Square CreateSquare() => new Square { ColorFigure = Colors.Blue};
	}
	public class GreenSquareCreator : SquareCreator
	{
		public override Square CreateSquare() => new Square { ColorFigure = Colors.Green };
	}
}
