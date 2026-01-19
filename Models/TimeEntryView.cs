namespace TimeReporting.Models;

public class TimeEntryView
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int TaskId { get; set; }

    public string WorkDate { get; set; } = "";
    public int Minutes { get; set; }
    public string? Note { get; set; }

    public string UserName { get; set; } = "";
    public string ProjectName { get; set; } = "";
    public string TaskName { get; set; } = "";
}
