using System;
using System.Collections.Generic;
using System.Linq;

public class Data
{
    public string Value { get; set; }
    public DateTime Date { get; set; }
    public bool IsValid { get; set; }
}

public class ReportGenerator
{
    // Единая подготовка данных для всех отчётов
    private List<Data> PrepareData(List<Data> data)
    {
        return data
            .Where(d => d.IsValid)
            .OrderBy(d => d.Date)
            .ToList();
    }

    public string GeneratePDFReport(List<Data> data)
    {
        var preparedData = PrepareData(data);
        return $"PDF: {preparedData.Count} items";
    }

    public string GenerateCSVReport(List<Data> data)
    {
        var preparedData = PrepareData(data);
        return string.Join(",", preparedData.Select(d => d.Value));
    }

    public string GenerateHTMLReport(List<Data> data)
    {
        var preparedData = PrepareData(data);
        return $"<html><body>Items: {preparedData.Count}</body></html>";
    }
}

