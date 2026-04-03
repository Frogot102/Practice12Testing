using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice12Testing
{
    public class Letter
    {
        private char _char;

        public Letter(char c)
        {
            if (!char.IsLetter(c))
                throw new ArgumentException("Input must be a letter.");
            _char = char.ToLower(c);
        }

        public char Char => _char;

        public int GetCaesarCode(int shift)
        {
            int baseCode = _char - 'a';
            int shifted = (baseCode + shift) % 26;
            if (shifted < 0) shifted += 26;
            return shifted;
        }

        public char EncodeWithCaesar(int shift)
        {
            int encodedIndex = (_char - 'a' + shift) % 26;
            if (encodedIndex < 0) encodedIndex += 26;
            return (char)('a' + encodedIndex);
        }

        public char DecodeWithCaesar(int shift)
        {
            int decodedIndex = (_char - 'a' - shift) % 26;
            if (decodedIndex < 0) decodedIndex += 26;
            return (char)('a' + decodedIndex);
        }
    }
}
