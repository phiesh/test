using ClassLibrary1;

namespace TestProject1
{
    public class LogicTests
    {
        [Fact]
        public void StartsWithRed()
        {
            ClassLibrary1.TrafficLight light = new ClassLibrary1.TrafficLight();

            Assert.Equal(LightColor.Red, light.CurrentColor);
        }

        [Fact]
        public void Next_CyclesRedYellowGreenRed()
        {
            ClassLibrary1.TrafficLight light = new ClassLibrary1.TrafficLight();

            Assert.Equal(LightColor.Yellow, light.Next());
            Assert.Equal(LightColor.Green, light.Next());
            Assert.Equal(LightColor.Red, light.Next());
        }

        [Fact]
        public void TryParseInterval_AcceptsBoundaryValues()
        {
            Assert.True(ClassLibrary1.TrafficLight.TryParseInterval("1", out int one, out _));
            Assert.Equal(1, one);
            Assert.True(ClassLibrary1.TrafficLight.TryParseInterval("60", out int sixty, out _));
            Assert.Equal(60, sixty);
        }

        [Fact]
        public void TryParseInterval_RejectsInvalidValues()
        {
            Assert.False(ClassLibrary1.TrafficLight.TryParseInterval("0", out _, out string error));
            Assert.NotEqual(string.Empty, error);
            Assert.False(ClassLibrary1.TrafficLight.TryParseInterval("61", out _, out _));
            Assert.False(ClassLibrary1.TrafficLight.TryParseInterval("abc", out _, out _));
            Assert.False(ClassLibrary1.TrafficLight.TryParseInterval("", out _, out _));
        }

        [Fact]
        public void DebugLogic_StoresLastMessage()
        {
            DebugLogic.Write("Проверка отладки");

            Assert.Contains("Проверка отладки", DebugLogic.LastMessage);
        }
    
        [Fact]
        public void TryParseInterval_TrimsSpaces()
        {
            Assert.True(TrafficLight.TryParseInterval(" 15 ", out int seconds, out _));
            Assert.Equal(15, seconds);
        }

        [Fact]
        public void TryParseInterval_RejectsNegativeAndDecimal()
        {
            Assert.False(TrafficLight.TryParseInterval("-1", out _, out _));
            Assert.False(TrafficLight.TryParseInterval("1.5", out _, out _));
        }

        [Fact]
        public void TryParseInterval_RejectsNull()
        {
            Assert.False(TrafficLight.TryParseInterval(null, out _, out _));
        }

        [Fact]
        public void Next_ReturnsCurrentColor()
        {
            TrafficLight light = new TrafficLight();
            LightColor color = light.Next();
            Assert.Equal(color, light.CurrentColor);
        }

        [Fact]
        public void Next_FromGreen_ReturnsRed()
        {
            TrafficLight light = new TrafficLight();
            light.Next();
            light.Next();
            light.Next();
            Assert.Equal(LightColor.Red, light.CurrentColor);
        }
}
}
