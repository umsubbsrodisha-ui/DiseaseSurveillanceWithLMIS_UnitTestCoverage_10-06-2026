namespace Surveillance.Application.DTOs.RegisterImport;

public class RegisterOcrResultDto
{
    public string SourceFileName { get; set; } = string.Empty;
    public string OcrText { get; set; } = string.Empty;
    public List<RegisterImportRowDto> Rows { get; set; } = new();
    public List<string> Warnings { get; set; } = new();
}
