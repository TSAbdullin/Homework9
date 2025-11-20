using Homework9.Enums;

namespace Homework9.Classes
{
    internal class Rectangle : Point
    {
        public double Width { get; set; }
        public double Height { get; set; }

        public Rectangle(int x, int y, double width, double height, FigureColor color, bool isVisible = true)
            : base(x, y, color, isVisible)
        {
            Width = width;
            Height = height;
        }

        public override double GetArea()
        {
            return Width * Height;
        }

        public override void PrintInfo()
        {
            base.PrintInfo();
            Console.WriteLine($"Ширина: {Width}\nВысота: {Height}\nПлощадь прямоугольника: {Math.Round(GetArea(), 2)}");
        }
    }
}
