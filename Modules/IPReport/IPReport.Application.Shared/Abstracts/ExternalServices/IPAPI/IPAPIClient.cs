using IPReport.Application.Shared.DTOs.ExternalServices.IPAPI;

namespace IPReport.Application.Shared.Abstracts.ExternalServices.IPAPI
{
    /// <summary>
    /// Defines the external service contract for retrieving IP geolocation and network data from IP-API.
    /// </summary>
    public interface IIPAPIClient
    {
        /// <summary>
        /// Requests IP geolocation and network data from IP-API by the provided IP address.
        /// </summary>
        /// <param name="ipAddress"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<OutputIPGeolocationResultDto?> GetGeoLocationAsync(string ipAddress, CancellationToken cancellationToken);
    }
}
