namespace ActiviteitApp.API.Models;

public class Registration
{
    public int Id { get; set; }

    public int ChildId { get; set; }
    public Child? Child { get; set; }

    public int ActivityId { get; set; }
    public Activity? Activity { get; set; }

    public string Status { get; set; } = "pending";
    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
    public string? Notes { get; set; }
}
