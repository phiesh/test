using ClassLibrary1;

namespace TestProject1
{
    public class LogicTests
    {
        [Fact]
        public void Address_Valid_IsNormalized()
        {
            bool ok = TaxiLogic.TryValidateAddress("  Ломоносова ,  29 ", out string address, out _);

            Assert.True(ok);
            Assert.Equal("ломоносова, 29", address);
        }

        [Fact]
        public void Address_InvalidHouse_IsRejected()
        {
            Assert.False(TaxiLogic.TryValidateAddress("Ломоносова, 0", out _, out string error));
            Assert.NotEqual(string.Empty, error);
            Assert.False(TaxiLogic.TryValidateAddress("Ломоносова, abc", out _, out _));
            Assert.False(TaxiLogic.TryValidateAddress("Ломоносова 29", out _, out _));
            Assert.False(TaxiLogic.TryValidateAddress(", 29", out _, out _));
        }

        [Fact]
        public void Phone_Validation_AcceptsSupportedFormats()
        {
            Assert.True(TaxiLogic.IsValidPhone("+79991234567"));
            Assert.True(TaxiLogic.IsValidPhone("89991234567"));
        }

        [Fact]
        public void Phone_Validation_RejectsBadFormats()
        {
            Assert.False(TaxiLogic.IsValidPhone("+7 999 123-45-67"));
            Assert.False(TaxiLogic.IsValidPhone("+19991234567"));
            Assert.False(TaxiLogic.IsValidPhone("9991234567"));
            Assert.False(TaxiLogic.IsValidPhone("abc"));
        }

        [Fact]
        public void Order_SameAddresses_IsRejected()
        {
            bool ok = TaxiLogic.TryCreateOrder("Ломоносова, 29", "  ломоносова , 29 ", "+79991234567", true, out string error);

            Assert.False(ok);
            Assert.Contains("совпадают", error);
        }

        [Fact]
        public void Order_ValidDesktopAndMobile()
        {
            Assert.True(TaxiLogic.TryCreateOrder("Ломоносова, 29", "Мира, 10", "+79991234567", true, out _));
            Assert.True(TaxiLogic.TryCreateOrder("Ломоносова, 29", "Мира, 10", "", false, out _));
        }

        [Fact]
        public void Order_InvalidPhone_NamesProblemField()
        {
            bool ok = TaxiLogic.TryCreateOrder("Ломоносова, 29", "Мира, 10", "123", true, out string error);

            Assert.False(ok);
            Assert.Contains("Номер телефона", error);
        }

        [Fact]
        public void DebugLogic_StoresLastMessage()
        {
            DebugLogic.Write("Проверка");
            Assert.Contains("Проверка", DebugLogic.LastMessage);
        }
    
        [Fact]
        public void Order_MobileSkipsPhoneValidation()
        {
            Assert.True(TaxiLogic.TryCreateOrder("Ломоносова, 29", "Мира, 10", null, false, out _));
        }

        [Fact]
        public void Order_InvalidFrom_NamesField()
        {
            Assert.False(TaxiLogic.TryCreateOrder("abc", "Мира, 10", null, false, out string error));
            Assert.Contains("Откуда", error);
        }
}
}
