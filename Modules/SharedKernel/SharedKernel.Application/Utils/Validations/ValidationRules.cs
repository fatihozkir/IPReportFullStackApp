using System.Net;
using System.Text.RegularExpressions;

namespace SharedKernel.Application.Utils.Validations
{
    /// <summary>
    /// Provides the shared validation rules used by the application modules
    /// </summary>
    public static class ValidationRules
    {
        private static readonly Regex EmailRegex = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled | RegexOptions.IgnoreCase);

        /// <summary>
        /// Checks whether the provided email address is valid
        /// </summary>
        /// <param name="email"></param>
        /// <returns></returns>
        public static bool IsValidEmail(string email)
        {
            return !string.IsNullOrWhiteSpace(email) && EmailRegex.IsMatch(email);
        }

        /// <summary>
        /// Checks whether the provided value is an absolute HTTP or HTTPS URL
        /// </summary>
        /// <param name="url"></param>
        /// <returns></returns>
        public static bool IsValidUrl(string url)
        {
            if (string.IsNullOrWhiteSpace(url)) return false;
            return Uri.TryCreate(url, UriKind.Absolute, out Uri? uriResult) && (uriResult?.Scheme == Uri.UriSchemeHttp || uriResult?.Scheme == Uri.UriSchemeHttps);
        }

        /// <summary>
        /// Checks whether the provided value is a valid IP address
        /// </summary>
        /// <param name="ipAddress"></param>
        /// <returns></returns>
        public static bool IsValidIpAddress(string ipAddress)
        {
            return !string.IsNullOrWhiteSpace(ipAddress) && IPAddress.TryParse(ipAddress, out _);
        }
    }
}
