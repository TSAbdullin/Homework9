using Homework9.Enums;

namespace Homework9.Classes
{
    internal class Point : Figure
    {
        public int X { get; set; }
        public int Y { get; set; }

        public Point(int x, int y, FigureColor color, bool isVisible = true)
            : base(color, isVisible)
        {
            X = x;
            Y = y;
        }

        public override void HorizontalMovement(int x)
        {
            X += x;
        }

        public override void VerticalMovement(int y)
        {
            Y += y;
        }

        public override double GetArea() => 0; // вернет 0, поскольку это точка

        public override void PrintInfo()
        {
            base.PrintInfo();
            Console.WriteLine($"Координаты: ({X}, {Y})");
        }
    }
}
