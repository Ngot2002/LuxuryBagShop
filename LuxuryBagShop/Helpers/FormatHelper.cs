using System.Globalization;

public static class FormatHelper
{
    public static string VND(decimal amount)
    {
        return string.Format(new CultureInfo("vi-VN"), "{0:N0} đ", amount);
    }
}