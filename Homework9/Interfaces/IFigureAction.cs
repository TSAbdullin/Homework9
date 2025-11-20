using Homework9.Enums;

namespace Homework9.Interfaces
{
    internal interface IFigureAction
    {
        void HorizontalMovement(int x);
        void VerticalMovement(int y);
        void ChangeColor(FigureColor newColor);
        void SetVisible(bool isVisible);
    }
}
