using System.IO.Compression;
using System.Security;
using System.Text;
using Surveillance.Application.DTOs.RegisterImport;
using Surveillance.Application.Interfaces.Services;

namespace Surveillance.Infrastructure.Services.Ocr;

public class RegisterExcelExportService : IRegisterExcelExportService
{
    public byte[] ExportToExcel(List<RegisterImportRowDto> rows)
    {
        using var memory = new MemoryStream();
        using (var archive = new ZipArchive(memory, ZipArchiveMode.Create, leaveOpen: true))
        {
            AddEntry(archive, "[Content_Types].xml", ContentTypesXml());
            AddEntry(archive, "_rels/.rels", RootRelsXml());
            AddEntry(archive, "xl/workbook.xml", WorkbookXml());
            AddEntry(archive, "xl/_rels/workbook.xml.rels", WorkbookRelsXml());
            AddEntry(archive, "xl/worksheets/sheet1.xml", SheetXml(rows));
            AddEntry(archive, "xl/styles.xml", StylesXml());
        }

        return memory.ToArray();
    }

    private static void AddEntry(ZipArchive archive, string path, string content)
    {
        var entry = archive.CreateEntry(path, CompressionLevel.Fastest);
        using var stream = entry.Open();
        using var writer = new StreamWriter(stream, new UTF8Encoding(false));
        writer.Write(content);
    }

    private static string SheetXml(List<RegisterImportRowDto> rows)
    {
        var sb = new StringBuilder();
        sb.Append("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
        sb.Append("<worksheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\"><sheetData>");

        var headers = new[] { "Sl No", "Patient Name", "Age", "Gender", "Phone", "Disease", "Address", "Confidence", "Remarks", "Raw OCR Text" };
        sb.Append(RowXml(1, headers, isHeader: true));

        var rowIndex = 2;
        foreach (var row in rows.Where(r => r.IsSelected))
        {
            var values = new[]
            {
                row.RowNumber.ToString(), row.PatientName, row.Age, row.Gender, row.Phone,
                row.DiseaseName, row.Address, row.Confidence.ToString("0.00"), row.Remarks, row.RawText
            };
            sb.Append(RowXml(rowIndex++, values, isHeader: false));
        }

        sb.Append("</sheetData></worksheet>");
        return sb.ToString();
    }

    private static string RowXml(int rowIndex, string[] values, bool isHeader)
    {
        var sb = new StringBuilder();
        sb.Append($"<row r=\"{rowIndex}\">");
        for (var i = 0; i < values.Length; i++)
        {
            var cellReference = ColumnName(i + 1) + rowIndex;
            var style = isHeader ? " s=\"1\"" : string.Empty;
            sb.Append($"<c r=\"{cellReference}\" t=\"inlineStr\"{style}><is><t>{SecurityElement.Escape(values[i] ?? string.Empty)}</t></is></c>");
        }
        sb.Append("</row>");
        return sb.ToString();
    }

    private static string ColumnName(int columnNumber)
    {
        var dividend = columnNumber;
        var columnName = string.Empty;
        while (dividend > 0)
        {
            var modulo = (dividend - 1) % 26;
            columnName = Convert.ToChar('A' + modulo) + columnName;
            dividend = (dividend - modulo) / 26;
        }
        return columnName;
    }

    private static string ContentTypesXml() => """
<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types">
  <Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/>
  <Default Extension="xml" ContentType="application/xml"/>
  <Override PartName="/xl/workbook.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml"/>
  <Override PartName="/xl/worksheets/sheet1.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml"/>
  <Override PartName="/xl/styles.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml"/>
</Types>
""";

    private static string RootRelsXml() => """
<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">
  <Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument" Target="xl/workbook.xml"/>
</Relationships>
""";

    private static string WorkbookXml() => """
<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<workbook xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main" xmlns:r="http://schemas.openxmlformats.org/officeDocument/2006/relationships">
  <sheets><sheet name="Register Import" sheetId="1" r:id="rId1"/></sheets>
</workbook>
""";

    private static string WorkbookRelsXml() => """
<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">
  <Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet" Target="worksheets/sheet1.xml"/>
  <Relationship Id="rId2" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles" Target="styles.xml"/>
</Relationships>
""";

    private static string StylesXml() => """
<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<styleSheet xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main">
  <fonts count="2"><font/><font><b/></font></fonts>
  <fills count="1"><fill><patternFill patternType="none"/></fill></fills>
  <borders count="1"><border/></borders>
  <cellStyleXfs count="1"><xf numFmtId="0" fontId="0" fillId="0" borderId="0"/></cellStyleXfs>
  <cellXfs count="2"><xf numFmtId="0" fontId="0" fillId="0" borderId="0" xfId="0"/><xf numFmtId="0" fontId="1" fillId="0" borderId="0" xfId="0" applyFont="1"/></cellXfs>
</styleSheet>
""";
}
