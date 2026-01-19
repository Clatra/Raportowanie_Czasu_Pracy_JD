namespace TimeReporting.Models;

public class ReportRow
{
    public string A { get; set; } = ""; // np. user lub project
    public string B { get; set; } = ""; // np. project (dla user x project)
    public int TotalMinutes { get; set; }
    public double TotalHours => TotalMinutes / 60.0;
}
