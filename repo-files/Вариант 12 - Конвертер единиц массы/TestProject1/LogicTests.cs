using ClassLibrary1;

namespace TestProject1
{
    public class LogicTests
    {
        [Fact]
        public void TryValue_Integer()
        {
            Assert.True(Logic.TryValue("5", out decimal value));
            Assert.Equal(5m, value);
        }

        [Fact]
        public void TryValue_CommaAndDot()
        {
            Assert.True(Logic.TryValue("2,5", out decimal comma));
            Assert.Equal(2.5m, comma);
            Assert.True(Logic.TryValue("2.5", out decimal dot));
            Assert.Equal(2.5m, dot);
        }

        [Fact]
        public void TryValue_Zero_Allowed()
        {
            Assert.True(Logic.TryValue("0", out decimal value));
            Assert.Equal(0m, value);
        }

        [Fact]
        public void TryValue_Empty_ReturnsFalse()
        {
            Assert.False(Logic.TryValue("", out _));
            Assert.False(Logic.TryValue("   ", out _));
            Assert.False(Logic.TryValue(null, out _));
        }

        [Fact]
        public void TryValue_Negative_ReturnsFalse()
        {
            Assert.False(Logic.TryValue("-5", out _));
        }

        [Fact]
        public void TryValue_InvalidText_ReturnsFalse()
        {
            Assert.False(Logic.TryValue("abc", out _));
        }

        [Fact]
        public void Convert_KilogramsToGrams()
        {
            Assert.Equal(2500m, Logic.Convert(2.5m, MassUnit.Kilogram, MassUnit.Gram));
        }

        [Fact]
        public void Convert_CentnersAndTons()
        {
            Assert.Equal(300m, Logic.Convert(3m, MassUnit.Centner, MassUnit.Kilogram));
            Assert.Equal(10m, Logic.Convert(1m, MassUnit.Ton, MassUnit.Centner));
        }

        [Fact]
        public void Convert_SameUnit_ReturnsValue()
        {
            Assert.Equal(12.34m, Logic.Convert(12.34m, MassUnit.Ton, MassUnit.Ton));
        }

        [Fact]
        public void NamesAndDefaultDirection()
        {
            Assert.Equal("г", Logic.Name(MassUnit.Gram));
            Assert.Equal("кг", Logic.Name(MassUnit.Kilogram));
            Assert.Equal("ц", Logic.Name(MassUnit.Centner));
            Assert.Equal("т", Logic.Name(MassUnit.Ton));
            Assert.Equal(MassUnit.Kilogram, Logic.DefaultFrom);
            Assert.Equal(MassUnit.Gram, Logic.DefaultTo);
        }
    }
}
