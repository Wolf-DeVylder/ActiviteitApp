namespace ActiviteitApp.API.Models;

public class Activity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Location { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int? MaxParticipants { get; set; }
    public decimal? Price { get; set; }

    public int? CreatedBy { get; set; }
    public Parent? CreatedByParent { get; set; }

    public List<Registration> Registrations { get; set; } = new();
}
