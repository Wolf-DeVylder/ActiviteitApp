namespace ActiviteitApp.API.Models;

public class Child
{
    public int Id { get; set; }
    public int ParentId { get; set; }

    public string FirstName { get; set; } = string.Empty;
    public string? LastName { get; set; }
    public DateOnly? BirthDate { get; set; }
    public string? Allergies { get; set; }
    public string? Notes { get; set; }

    public Parent? Parent { get; set; }
    public List<Registration> Registrations { get; set; } = new();
}
