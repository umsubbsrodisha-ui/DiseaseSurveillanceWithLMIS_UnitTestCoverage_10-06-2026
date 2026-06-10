using Surveillance.Application.DTOs.RegisterImport;

namespace Surveillance.Application.Interfaces.Services;

public interface IRegisterOcrService
{
    Task<RegisterOcrResultDto> ExtractRegisterRowsAsync(
        Stream fileStream,
        string fileName,
        CancellationToken cancellationToken = default);
}
