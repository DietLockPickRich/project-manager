using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;


namespace projectmanager.Models;

[Index(nameof(ClientNumber), IsUnique = true)]
public class Client
{
    [Key]
    public int Id { get; set; }
    public required string ClientName { get; set; }
    public string? ContactPerson { get; set; }
    public required string ClientNumber { get; set; }
    public DateTime DateAdded { get; set; }
    public ICollection<Project> Projects { get; set; } = new List<Project>();
}
