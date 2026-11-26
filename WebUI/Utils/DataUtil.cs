using System.Globalization;
using System.Text;

namespace Omu.StoreAwesome.WebUI.Utils
{
    public static class DataUtil
    {
        public static string FoldDiacritics(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return string.Empty;

            // Handle Romanian letters that don't decompose cleanly via FormD
            var replaced = input
                .Replace('ș', 's').Replace('Ș', 's')
                .Replace('ş', 's').Replace('Ş', 's')
                .Replace('ț', 't').Replace('Ț', 't')
                .Replace('ţ', 't').Replace('Ţ', 't');

            var normalized = replaced.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder(normalized.Length);

            foreach (var c in normalized)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(char.ToLowerInvariant(c));
                }
            }

            return sb.ToString().Normalize(NormalizationForm.FormC);
        }
    }
}