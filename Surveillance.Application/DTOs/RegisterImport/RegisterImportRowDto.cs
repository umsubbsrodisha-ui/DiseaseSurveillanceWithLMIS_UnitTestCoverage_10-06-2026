namespace Surveillance.Application.DTOs.RegisterImport;

public class RegisterImportRowDto
{
    public int RowNumber { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public string Age { get; set; } = string.Empty;
    public string Gender { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string DiseaseName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string RawText { get; set; } = string.Empty;
    public decimal Confidence { get; set; }
    public bool IsSelected { get; set; } = true;
    public string Remarks { get; set; } = string.Empty;
}
