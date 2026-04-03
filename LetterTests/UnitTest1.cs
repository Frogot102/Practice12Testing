using Xunit;
using Practice12Testing;

namespace LetterTests
{
    using Xunit;
    using Practice12Testing; // или CipherModule — зависит от имени проекта модуля

    namespace LetterTests
    {
        public class LetterTests
        {
            [Theory]
            [InlineData('a', 0, 0)]
            [InlineData('a', 1, 1)]
            [InlineData('z', 1, 0)]
            [InlineData('b', -1, 0)]   // b(1) -1 = 0 → a
            [InlineData('a', -1, 25)]  // a(0) -1 = -1 → 25 → z
            public void GetCaesarCode_ShouldReturnCorrectIndex_Fixed(char inputChar, int shift, int expectedCode)
            {
                var letter = new Letter(inputChar);
                Assert.Equal(expectedCode, letter.GetCaesarCode(shift));
            }

            // ✅ ИСПРАВЛЕННЫЙ ТЕСТ: проверяем обратимость кодирования/декодирования
            [Theory]
            [InlineData('a', 3)]      // a +3 = d → d -3 = a
            [InlineData('z', 1)]      // z +1 = a → a -1 = z
            [InlineData('m', 13)]     // m +13 = z → z -13 = m
            [InlineData('b', -1)]     // b -1 = a → a +1 = b
            public void DecodeWithCaesar_ShouldReverseEncode(char original, int shift)
            {
                var letter = new Letter(original);
                char encoded = letter.EncodeWithCaesar(shift);
                var encodedLetter = new Letter(encoded);
                char decoded = encodedLetter.DecodeWithCaesar(shift);
                Assert.Equal(original, decoded);
            }

            [Theory]
            [InlineData('a', 0, 'a')]
            [InlineData('a', 1, 'b')]
            [InlineData('z', 1, 'a')]
            [InlineData('b', -1, 'a')]
            [InlineData('a', -1, 'z')]
            public void EncodeWithCaesar_ShouldReturnCorrectEncodedChar(char inputChar, int shift, char expectedEncoded)
            {
                var letter = new Letter(inputChar);
                Assert.Equal(expectedEncoded, letter.EncodeWithCaesar(shift));
            }

            [Fact]
            public void Constructor_ShouldThrowExceptionForNonLetter()
            {
                Assert.Throws<ArgumentException>(() => new Letter('1'));
                Assert.Throws<ArgumentException>(() => new Letter('!'));
            }
        }
    }
}