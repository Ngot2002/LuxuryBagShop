using System.Text;
using System.Text.RegularExpressions;

namespace LuxuryBagShop.Helpers
{
    public static class StringHelper
    {
        public static string RemoveVietnameseTone(string text)
        {
            if (string.IsNullOrEmpty(text))
                return text;

            text = text.Normalize(NormalizationForm.FormD);

            var sb = new StringBuilder();

            foreach (var c in text)
            {
                var unicodeCategory =
                    System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c);

                if (unicodeCategory !=
                    System.Globalization.UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(c);
                }
            }

            text = sb.ToString().Normalize(NormalizationForm.FormC);

            text = Regex.Replace(text, "[đĐ]", m =>
                m.Value == "đ" ? "d" : "D");

            return text.ToLower();
        }
    }
}