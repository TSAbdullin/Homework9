using Homework9.Enums;

namespace Homework9.Classes
{
    internal class Circle : Point
    {
        public double Radius { get; set; }

        public Circle(int x, int y, double radius, FigureColor color, bool isVisible = true)
            : base(x, y, color, isVisible)
        {
            Radius = radius;
        }

        public override double GetArea()
        {
            return Math.PI * Radius * Radius;
        }

        public override void PrintInfo()
        {
            base.PrintInfo();
            Console.WriteLine($"Радиус: {Radius}\nПлощадь окружности: {Math.Round(GetArea(), 2)}");
        }
    }
}
