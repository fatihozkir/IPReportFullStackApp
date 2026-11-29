using IPReport.Application.Shared.DTOs.ExternalServices.IPAPI;

namespace IPReport.Application.Shared.Abstracts.ExternalServices.IPAPI
{
    public interface IIPAPIClient
    {
        Task<OutputIPGeolocationResultDto?> GetGeoLocationAsync(string ipAddress, CancellationToken cancellationToken);
    }
}
