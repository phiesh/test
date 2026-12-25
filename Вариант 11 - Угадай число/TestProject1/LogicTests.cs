using ClassLibrary1;

namespace TestProject1
{
    public class LogicTests
    {
        [Fact]
        public void TryRange_Valid()
        {
            Assert.True(Logic.TryRange("10", "20", out int min, out int max));
            Assert.Equal(10, min);
            Assert.Equal(20, max);
        }

        [Fact]
        public void TryRange_Default()
        {
            Assert.True(Logic.TryRange("1", "100", out int min, out int max));
            Assert.Equal(Logic.DefaultMin, min);
            Assert.Equal(Logic.DefaultMax, max);
        }

        [Fact]
        public void TryRange_MinNotLessMax_ReturnsFalse()
        {
            Assert.False(Logic.TryRange("50", "50", out _, out _));
            Assert.False(Logic.TryRange("60", "50", out _, out _));
        }

        [Fact]
        public void TryRange_OutsideLimits_ReturnsFalse()
        {
            Assert.False(Logic.TryRange("-1000001", "100", out _, out _));
            Assert.False(Logic.TryRange("0", "1000001", out _, out _));
        }

        [Fact]
        public void TryRange_InvalidText_ReturnsFalse()
        {
            Assert.False(Logic.TryRange("abc", "100", out _, out _));
            Assert.False(Logic.TryRange("1", "", out _, out _));
        }

        [Fact]
        public void NewSecret_InRange()
        {
            int secret = Logic.NewSecret(10, 20);
            Assert.InRange(secret, 10, 20);
        }

        [Fact]
        public void TryGuess_ValidAndOutOfRange()
        {
            Assert.True(Logic.TryGuess("15", 10, 20, out int guess));
            Assert.Equal(15, guess);
            Assert.False(Logic.TryGuess("9", 10, 20, out _));
            Assert.False(Logic.TryGuess("21", 10, 20, out _));
            Assert.False(Logic.TryGuess("abc", 10, 20, out _));
        }

        [Fact]
        public void Hint_Less_ReturnsMore()
        {
            Assert.Equal("Загаданное число больше", Logic.Hint(42, 20));
        }

        [Fact]
        public void Hint_Greater_ReturnsLess()
        {
            Assert.Equal("Загаданное число меньше", Logic.Hint(42, 60));
        }

        [Fact]
        public void Hint_Equal_ReturnsWin()
        {
            Assert.Contains("Победа", Logic.Hint(42, 42));
            Assert.True(Logic.IsWin(42, 42));
            Assert.False(Logic.IsWin(42, 41));
        }
    }
}
