using Homework9.Interfaces;
using System.Text;

namespace Homework9.Classes
{
    internal class BCipher : ICipher
    {
        private string _lower = "абвгдежзийклмнопрстуфхцчшщъыьэюя";
        private string _upper = "АБВГДЕЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ";

        private char Mirror(char c, string alphabet)
        {
            int index = alphabet.IndexOf(c);
            if (index == -1)
                return c; // не буква — не меняем

            int mirroredIndex = alphabet.Length - 1 - index;
            return alphabet[mirroredIndex];
        }

        public string Encode(string text)
        {
            StringBuilder result = new StringBuilder(text.Length);

            foreach (char c in text)
            {
                if (char.IsLower(c))
                    result.Append(Mirror(c, _lower));
                else if (char.IsUpper(c))
                    result.Append(Mirror(c, _upper));
                else
                    result.Append(c);
            }

            return result.ToString();
        }

        public string Decode(string text)
        {
            // операция симметричная encode и decode одинаковы
            return Encode(text);
        }
    }
}
