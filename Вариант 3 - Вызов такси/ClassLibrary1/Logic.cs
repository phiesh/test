using System.Text.RegularExpressions;

namespace ClassLibrary1
{
    public static class TaxiLogic
    {
        public static bool TryValidateAddress(string? text, out string normalized, out string error)
        {
            normalized = string.Empty;
            error = string.Empty;

            if (string.IsNullOrWhiteSpace(text))
            {
                error = "Введите адрес в формате «Улица, дом».";
                return false;
            }

            string[] parts = text.Split(',');

            if (parts.Length != 2)
            {
                error = "Адрес должен быть в формате «Улица, дом».";
                return false;
            }

            string street = Regex.Replace(parts[0].Trim(), @"\s+", " ").ToLowerInvariant();

            if (street.Length == 0)
            {
                error = "Название улицы не должно быть пустым.";
                return false;
            }

            if (!int.TryParse(parts[1].Trim(), out int house) || house <= 0)
            {
                error = "Номер дома должен быть положительным целым числом.";
                return false;
            }

            normalized = street + ", " + house;
            return true;
        }

        public static bool IsValidPhone(string? text)
        {
            return !string.IsNullOrWhiteSpace(text) && Regex.IsMatch(text.Trim(), @"^(\+7|8)\d{10}$");
        }

        public static bool TryCreateOrder(string? from, string? to, string? phone, bool checkPhone, out string error)
        {
            error = string.Empty;

            if (!TryValidateAddress(from, out string fromAddress, out error))
            {
                error = "Поле «Откуда»: " + error;
                return false;
            }

            if (!TryValidateAddress(to, out string toAddress, out error))
            {
                error = "Поле «Куда»: " + error;
                return false;
            }

            if (fromAddress == toAddress)
            {
                error = "Адреса отправления и назначения совпадают.";
                return false;
            }

            if (checkPhone && !IsValidPhone(phone))
            {
                error = "Поле «Номер телефона»: введите +7 и 10 цифр или 8 и 10 цифр без пробелов.";
                return false;
            }

            return true;
        }
    }
}
