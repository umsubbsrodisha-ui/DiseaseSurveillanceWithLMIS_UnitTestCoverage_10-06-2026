using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Surveillance.Application.DTOs.RegisterImport;
using Surveillance.Application.Interfaces.Services;

namespace Surveillance.Infrastructure.Services.Ocr;

public class LocalRegisterOcrService : IRegisterOcrService
{
    private readonly IConfiguration _configuration;
    private readonly IHostEnvironment _environment;

    public LocalRegisterOcrService(IConfiguration configuration, IHostEnvironment environment)
    {
        _configuration = configuration;
        _environment = environment;
    }

    public async Task<RegisterOcrResultDto> ExtractRegisterRowsAsync(
        Stream fileStream,
        string fileName,
        CancellationToken cancellationToken = default)
    {
        var result = new RegisterOcrResultDto { SourceFileName = fileName };
        var extension = Path.GetExtension(fileName).ToLowerInvariant();

        string rawText;

        if (extension is ".txt" or ".csv")
        {
            using var reader = new StreamReader(fileStream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true, leaveOpen: false);
            rawText = await reader.ReadToEndAsync(cancellationToken);
        }
        else
        {
            rawText = await RunTesseractCliAsync(fileStream, extension, cancellationToken);
        }

        result.OcrText = rawText;
        result.Rows = ParseRegisterRows(rawText);

        if (result.Rows.Count == 0)
        {
            result.Warnings.Add("No structured rows were detected. Try a clearer image or upload OCR text/CSV for testing.");
        }

        if (extension is not ".txt" and not ".csv")
        {
            result.Warnings.Add("Local OCR uses Tesseract CLI. Install Tesseract on the NIC/server machine and configure RegisterOcr:TesseractPath if needed.");
        }

        return result;
    }

    private async Task<string> RunTesseractCliAsync(Stream imageStream, string extension, CancellationToken cancellationToken)
    {
        var uploadFolder = Path.Combine(_environment.ContentRootPath, "App_Data", "RegisterOcr");
        Directory.CreateDirectory(uploadFolder);

        if (string.IsNullOrWhiteSpace(extension))
        {
            extension = ".jpg";
        }

        var imagePath = Path.Combine(uploadFolder, $"register_{DateTime.UtcNow:yyyyMMddHHmmssfff}{extension}");
        await using (var fs = File.Create(imagePath))
        {
            await imageStream.CopyToAsync(fs, cancellationToken);
        }

        var outputBasePath = Path.Combine(uploadFolder, Path.GetFileNameWithoutExtension(imagePath));
        var tesseractPath = _configuration["RegisterOcr:TesseractPath"];

        if (string.IsNullOrWhiteSpace(tesseractPath))
        {
            tesseractPath = "tesseract";
        }

        var languages = _configuration["RegisterOcr:Languages"];
        if (string.IsNullOrWhiteSpace(languages))
        {
            languages = "eng";
        }

        var psm = _configuration["RegisterOcr:PageSegmentationMode"];
        if (string.IsNullOrWhiteSpace(psm))
        {
            psm = "6";
        }

        var arguments = $"\"{imagePath}\" \"{outputBasePath}\" -l {languages} --psm {psm}";

        var startInfo = new ProcessStartInfo
        {
            FileName = tesseractPath,
            Arguments = arguments,
            RedirectStandardError = true,
            RedirectStandardOutput = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        try
        {
            using var process = Process.Start(startInfo);
            if (process is null)
            {
                throw new InvalidOperationException("Unable to start local OCR process.");
            }

            await process.WaitForExitAsync(cancellationToken);

            if (process.ExitCode != 0)
            {
                var error = await process.StandardError.ReadToEndAsync(cancellationToken);
                throw new InvalidOperationException($"Tesseract OCR failed: {error}");
            }

            var txtPath = outputBasePath + ".txt";
            return File.Exists(txtPath)
                ? await File.ReadAllTextAsync(txtPath, cancellationToken)
                : string.Empty;
        }
        catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or FileNotFoundException)
        {
            throw new InvalidOperationException(
                "Tesseract OCR is not installed or not available in PATH. Install Tesseract locally, or set RegisterOcr:TesseractPath in appsettings.json.", ex);
        }
    }

    private static List<RegisterImportRowDto> ParseRegisterRows(string rawText)
    {
        var rows = new List<RegisterImportRowDto>();
        if (string.IsNullOrWhiteSpace(rawText))
        {
            return rows;
        }

        var lines = rawText
            .Replace("\r", "")
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(line => !IsHeaderOrNoise(line))
            .ToList();

        var rowNo = 1;
        foreach (var line in lines)
        {
            var normalized = Regex.Replace(line, "\\s+", " ").Trim();
            if (normalized.Length < 3)
            {
                continue;
            }

            var parts = SplitColumns(normalized);
            var row = MapPartsToRow(parts, normalized, rowNo);

            if (!string.IsNullOrWhiteSpace(row.PatientName) || !string.IsNullOrWhiteSpace(row.DiseaseName) || !string.IsNullOrWhiteSpace(row.Phone))
            {
                rows.Add(row);
                rowNo++;
            }
        }

        return rows;
    }

    private static bool IsHeaderOrNoise(string line)
    {
        var value = line.Trim().ToLowerInvariant();
        if (value.Length < 2) return true;

        return value.Contains("patient name") ||
               value.Contains("register") ||
               value.Contains("hospital") ||
               value.Contains("sl no") ||
               value.Contains("serial") ||
               value.StartsWith("name age") ||
               value.StartsWith("date ");
    }

    private static string[] SplitColumns(string line)
    {
        if (line.Contains('|')) return line.Split('|', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        if (line.Contains(',')) return line.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        if (line.Contains('\t')) return line.Split('\t', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

        return Regex.Split(line, "\\s{2,}")
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Select(x => x.Trim())
            .ToArray();
    }

    private static RegisterImportRowDto MapPartsToRow(string[] parts, string raw, int rowNo)
    {
        var row = new RegisterImportRowDto
        {
            RowNumber = rowNo,
            RawText = raw,
            Confidence = parts.Length >= 4 ? 0.75m : 0.45m
        };

        if (parts.Length >= 6)
        {
            row.PatientName = Clean(parts[0]);
            row.Age = Clean(parts[1]);
            row.Gender = Clean(parts[2]);
            row.Phone = ExtractPhone(parts[3]);
            row.DiseaseName = Clean(parts[4]);
            row.Address = Clean(string.Join(' ', parts.Skip(5)));
            return row;
        }

        if (parts.Length >= 4)
        {
            row.PatientName = Clean(parts[0]);
            row.Age = ExtractAge(raw);
            row.Gender = ExtractGender(raw);
            row.Phone = ExtractPhone(raw);
            row.DiseaseName = Clean(parts[^2]);
            row.Address = Clean(parts[^1]);
            return row;
        }

        row.Phone = ExtractPhone(raw);
        row.Age = ExtractAge(raw);
        row.Gender = ExtractGender(raw);
        row.DiseaseName = ExtractDisease(raw);
        row.PatientName = Clean(RemoveKnownTokens(raw, row.Phone, row.Age, row.Gender, row.DiseaseName));
        return row;
    }

    private static string Clean(string? value) => Regex.Replace(value ?? string.Empty, "\\s+", " ").Trim(' ', '.', '-', ':');

    private static string ExtractPhone(string text)
    {
        var match = Regex.Match(text, @"(?<!\d)(?:\+91[-\s]?)?[6-9]\d{9}(?!\d)");
        return match.Success ? match.Value.Replace(" ", "").Replace("-", "") : string.Empty;
    }

    private static string ExtractAge(string text)
    {
        var match = Regex.Match(text, @"(?<!\d)(?:age[:\s]*)?(\d{1,3})(?!\d)", RegexOptions.IgnoreCase);
        return match.Success ? match.Groups[1].Value : string.Empty;
    }

    private static string ExtractGender(string text)
    {
        var match = Regex.Match(text, @"\b(Male|Female|M|F|Other)\b", RegexOptions.IgnoreCase);
        return match.Success ? match.Value.ToUpperInvariant() : string.Empty;
    }

    private static string ExtractDisease(string text)
    {
        var diseases = new[] { "Dengue", "Malaria", "Cholera", "Typhoid", "Tuberculosis", "TB", "Measles", "COVID", "Influenza", "Diarrhoea", "Diarrhea", "Chickenpox", "Hepatitis" };
        return diseases.FirstOrDefault(d => text.Contains(d, StringComparison.OrdinalIgnoreCase)) ?? string.Empty;
    }

    private static string RemoveKnownTokens(string text, params string[] tokens)
    {
        var value = text;
        foreach (var token in tokens.Where(t => !string.IsNullOrWhiteSpace(t)))
        {
            value = value.Replace(token, "", StringComparison.OrdinalIgnoreCase);
        }
        return value;
    }
}
