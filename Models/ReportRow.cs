namespace TimeReporting.Models;

public class ReportRow
{
    public string A { get; set; } = "";
    public string B { get; set; } = "";
    public int TotalMinutes { get; set; }
    public double TotalHours => TotalMinutes / 60.0;
}
