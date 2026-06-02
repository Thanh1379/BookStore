using System.Text.RegularExpressions;

namespace BookStore.Utilities
{
    public class StringNorm
    {
        public static string SanitizeInput(string input)
            {
                if (string.IsNullOrEmpty(input))
                    return string.Empty;

                // 1. Loại bỏ các ký tự điều khiển và ký tự đặc biệt nguy hiểm
                // Giữ lại chữ cái, số, khoảng trắng và một số dấu cơ bản an toàn
                string cleanInput = Regex.Replace(input, @"[^\w\s\.\@\-]", "");

                // 2. Chặn các từ khóa SQL phổ biến (không phân biệt hoa thường)
                string[] sqlKeywords = { "SELECT", "INSERT", "UPDATE", "DELETE", "DROP", "TRUNCATE", "UNION", "EXEC", "SCRIPT" };

                foreach (var word in sqlKeywords)
                {
                    string pattern = @"\b" + word + @"\b";
                    cleanInput = Regex.Replace(cleanInput, pattern, "", RegexOptions.IgnoreCase);
                }

                return cleanInput.Trim();
            }

        public static string? SanitizeUrl(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return null;

            url = url.Trim();

            // Validate structure and allow only HTTP/HTTPS
            if (Uri.TryCreate(url, UriKind.Absolute, out Uri? validatedUri))
            {
                if (validatedUri.Scheme == Uri.UriSchemeHttp || validatedUri.Scheme == Uri.UriSchemeHttps)
                {
                    return validatedUri.ToString();
                }
            }
            
            // Invalid URL or unsafe scheme
            return null;
        }
    }
}
