using Homework9.Classes;
using Homework9.Enums;

class Start
{
    public static void Main(string[] args)
    {
        /////////////////////////////////////
        Console.WriteLine("Упражнение 10.1. Создать интерфейс ICipher, который определяет методы поддержки\r\nшифрования строк. " +
            "В интерфейсе объявляются два метода encode() и decode(), которые\r\nиспользуются для шифрования и дешифрования строк, соответственно. " +
            "Создать класс\r\nACipher, реализующий интерфейс ICipher. Класс шифрует строку посредством сдвига\r\nкаждого символа " +
            "на одну «алфавитную» позицию выше. Например, в результате такого\r\nсдвига буква А становится буквой Б. Создать класс BCipher, " +
            "реализующий интерфейс\r\nICipher. Класс шифрует строку, выполняя замену каждой буквы, стоящей в алфавите на i-й\r\nпозиции, на букву " +
            "того же регистра, расположенную в алфавите на i-й позиции с конца\r\nалфавита. Например, буква В заменяется на букву Э. " +
            "Написать программу,\r\nдемонстрирующую функционирование классов.");

        var aCipher = new ACipher();
        var text = "ПрИвет";
        var textAEncode = aCipher.Encode(text);

        Console.WriteLine(textAEncode);
        Console.WriteLine(aCipher.Decode(textAEncode));

        var bCipher = new BCipher();
        var textBEncode = bCipher.Encode(text);
        Console.WriteLine(textBEncode);
        Console.WriteLine(bCipher.Decode(textBEncode));
        /////////////////////////////////////

        /////////////////////////////////////

        Point A = new Point(5, 10, FigureColor.Красный);
        A.PrintInfo();
        Console.WriteLine();

        A.HorizontalMovement(5);
        A.VerticalMovement(-3);
        A.ChangeColor(FigureColor.Синий);
        A.PrintInfo();
        Console.WriteLine();

        Circle circle = new Circle(0, 0, 5.5, FigureColor.Чёрный);
        circle.PrintInfo();
        Console.WriteLine();

        circle.HorizontalMovement(10);
        circle.VerticalMovement(10);
        circle.ChangeColor(FigureColor.Желтый);
        circle.PrintInfo();
        Console.WriteLine();

        Rectangle rectangle = new Rectangle(2, 4, 10, 6, FigureColor.Чёрный);
        rectangle.PrintInfo();
        Console.WriteLine();

        rectangle.HorizontalMovement(-2);
        rectangle.VerticalMovement(8);
        rectangle.ChangeColor(FigureColor.Фиолетовый);
        rectangle.PrintInfo();
        /////////////////////////////////////

    }
}