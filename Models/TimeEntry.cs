namespace TimeReporting.Models;

public class TimeEntry
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int TaskId { get; set; }
    public string WorkDate { get; set; } = "";
    public int Minutes { get; set; }
    public string? Note { get; set; }
}
