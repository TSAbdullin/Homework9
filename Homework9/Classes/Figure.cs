using Homework9.Enums;
using Homework9.Interfaces;

public abstract class Figure : IFigureAction
{
    public FigureColor Color { get; set; }
    public bool IsVisible { get; set; }

    public Figure(FigureColor color, bool isVisible = true)
    {
        Color = color;
        IsVisible = isVisible;
    }

    public abstract void HorizontalMovement(int x);

    public abstract void VerticalMovement(int y);

    public void ChangeColor(FigureColor newColor)
    {
        Color = newColor;
    }

    public void SetVisible(bool isVisible)
    {
        IsVisible = isVisible;
    }

    public abstract double GetArea();

    public virtual void PrintInfo()
    {
        Console.WriteLine($"Цвет: {Color}\nВидимость: {(IsVisible ? "видимая" : "невидимая")}");
    }
}