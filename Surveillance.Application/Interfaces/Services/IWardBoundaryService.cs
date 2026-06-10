using Surveillance.Application.DTOs;

namespace Surveillance.Application.Interfaces.Services
{
    public interface IWardBoundaryService
    {
        Task<WardDetectionResultDto> DetectWardAsync(
            double latitude,
            double longitude,
            CancellationToken cancellationToken = default);
    }
}