using ClassLibrary1;

namespace TestProject1
{
    public class LogicTests
    {
        [Fact]
        public void StartsWithZeroAndDefaultNorm()
        {
            WaterTrackerService service = new WaterTrackerService();

            Assert.Equal(0, service.TotalMl);
            Assert.Equal(2000, service.DailyNormMl);
        }

        [Fact]
        public void QuickButtons_AddFixedVolumes()
        {
            WaterTrackerService service = new WaterTrackerService();

            Assert.True(service.Add(200));
            Assert.True(service.Add(250));
            Assert.True(service.Add(500));
            Assert.Equal(950, service.TotalMl);
        }

        [Fact]
        public void TryAdd_ValidAndInvalidInput()
        {
            WaterTrackerService service = new WaterTrackerService();

            Assert.True(service.TryAdd("150", out _));
            Assert.Equal(150, service.TotalMl);
            Assert.False(service.TryAdd("0", out _));
            Assert.False(service.TryAdd("-5", out _));
            Assert.False(service.TryAdd("abc", out _));
            Assert.Equal(150, service.TotalMl);
        }

        [Fact]
        public void Percent_IsCalculatedFromNorm()
        {
            WaterTrackerService service = new WaterTrackerService();
            service.Add(500);

            Assert.Equal(25, service.Percent, 3);
        }

        [Fact]
        public void SetNorm_KeepsTotalAndRecalculatesPercent()
        {
            WaterTrackerService service = new WaterTrackerService();
            service.Add(500);

            Assert.True(service.TrySetNorm("1000", out _));
            Assert.Equal(500, service.TotalMl);
            Assert.Equal(50, service.Percent, 3);
        }

        [Fact]
        public void SetNorm_Invalid_DoesNotChangeNorm()
        {
            WaterTrackerService service = new WaterTrackerService();

            Assert.False(service.TrySetNorm("0", out _));
            Assert.False(service.TrySetNorm("-10", out _));
            Assert.False(service.TrySetNorm("abc", out _));
            Assert.Equal(2000, service.DailyNormMl);
        }

        [Fact]
        public void Percent_CanExceedHundred()
        {
            WaterTrackerService service = new WaterTrackerService();
            service.Add(2500);

            Assert.Equal(125, service.Percent, 3);
        }

        [Fact]
        public void DebugLogic_StoresLastMessage()
        {
            DebugLogic.Write("Проверка");
            Assert.Contains("Проверка", DebugLogic.LastMessage);
        }
    
        [Fact]
        public void Add_RejectsNonPositive()
        {
            WaterTrackerService service = new WaterTrackerService();
            Assert.False(service.Add(0));
            Assert.False(service.Add(-10));
            Assert.Equal(0, service.TotalMl);
        }

        [Fact]
        public void TryAdd_TrimsAndAdds()
        {
            WaterTrackerService service = new WaterTrackerService();
            Assert.True(service.TryAdd(" 250 ", out _));
            Assert.Equal(250, service.TotalMl);
        }
}
}
