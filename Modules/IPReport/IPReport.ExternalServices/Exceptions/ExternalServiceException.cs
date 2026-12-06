using System.Net;

namespace IPReport.ExternalServices.Exceptions
{
    /// <summary>
    /// The exception which represents an error returned by an external service
    /// </summary>
    public class ExternalServiceException : Exception
    {
        public string? ServiceName { get; }
        public HttpStatusCode? StatusCode { get; }
        public string? ResponseBody { get; }
        public ExternalServiceException(string message, string serviceName, HttpStatusCode? statusCode = null, string? responseBody = null, Exception? innerException = null) : base(message, innerException)
        {
            ServiceName = serviceName;
            StatusCode = statusCode;
            ResponseBody = responseBody;
        }
    }
}
