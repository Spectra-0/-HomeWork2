using System;

public class ReportGenerator
{
    public void GenerateReport(string format)
    {
        if (format == "PDF") { }
        else if (format == "Excel") { }
    }
}

class Program
{
    static void Main()
    {
        new ReportGenerator().GenerateReport("PDF");
    }
}