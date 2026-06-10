using Surveillance.Application.DTOs;

namespace Surveillance.Application.Interfaces.Services
{
    public interface IGeocodingService
    {
        Task<GeocodingResultDto> GeocodeAsync(
            string address,
            CancellationToken cancellationToken = default);
    }
}