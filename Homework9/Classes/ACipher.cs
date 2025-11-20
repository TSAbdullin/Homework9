using Homework9.Interfaces;
using System.Text;

namespace Homework9.Classes
{
    internal class ACipher : ICipher
    {
        private char _firstLower = 'а';
        private char _lastLower = 'я';
        private char _firstUpper = 'А';
        private char _lastUpper = 'Я';

        /// <summary>
        /// Вспомогательный метод, который переносит символ вперед
        /// </summary>
        /// <param name="c"></param>
        /// <param name="first"></param>
        /// <param name="last"></param>
        /// <param name="encode"></param>
        /// <returns></returns>
        private char Shift(char c, char first, char last, bool encode)
        {
            if (c < first || c > last)
                return c;

            if (encode)
            {
                return c == last ? first : (char)(c + 1);
            }
            else
            {
                return c == first ? last : (char)(c - 1);
            }
        }

        public string Encode(string text)
        {
            StringBuilder result = new StringBuilder(text.Length);

            foreach (char c in text)
            {
                if (char.IsLower(c))
                    result.Append(Shift(c, _firstLower, _lastLower, true));
                else if (char.IsUpper(c))
                    result.Append(Shift(c, _firstUpper, _lastUpper, true));
                else
                    result.Append(c); // символы вне алфавита просто копируем
            }

            return result.ToString();
        }

        public string Decode(string text)
        {
            StringBuilder result = new StringBuilder(text.Length);

            foreach (char c in text)
            {
                if (char.IsLower(c))
                    result.Append(Shift(c, _firstLower, _lastLower, false));
                else if (char.IsUpper(c))
                    result.Append(Shift(c, _firstUpper, _lastUpper, false));
                else
                    result.Append(c);
            }

            return result.ToString();
        }
    }
}