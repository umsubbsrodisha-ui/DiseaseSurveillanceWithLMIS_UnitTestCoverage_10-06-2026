using Surveillance.Application.DTOs.RegisterImport;

namespace Surveillance.Application.Interfaces.Services;

public interface IRegisterExcelExportService
{
    byte[] ExportToExcel(List<RegisterImportRowDto> rows);
}
