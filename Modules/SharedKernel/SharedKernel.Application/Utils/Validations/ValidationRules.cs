using System.Net;
using System.Text.RegularExpressions;

namespace SharedKernel.Application.Utils.Validations
{
    public static class ValidationRules
    {
        private static readonly Regex EmailRegex = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled | RegexOptions.IgnoreCase);

        public static bool IsValidEmail(string email)
        {
            return !string.IsNullOrWhiteSpace(email) && EmailRegex.IsMatch(email);
        }

        public static bool IsValidUrl(string url)
        {
            if (string.IsNullOrWhiteSpace(url)) return false;
            return Uri.TryCreate(url, UriKind.Absolute, out Uri? uriResult) && (uriResult?.Scheme == Uri.UriSchemeHttp || uriResult?.Scheme == Uri.UriSchemeHttps);
        }

        public static bool IsValidIpAddress(string ipAddress)
        {
            return !string.IsNullOrWhiteSpace(ipAddress) && IPAddress.TryParse(ipAddress, out _);
        }
    }
}
