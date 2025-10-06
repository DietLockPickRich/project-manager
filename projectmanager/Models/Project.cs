using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace projectmanager.Models;

[Index(nameof(ProjectNumber), IsUnique = true)]
public class Project
{
    [Key]
    public int Id { get; set; }
    public required string ProjectName { get; set; }
    public required string ProjectNumber { get; set; }
    public ProjectStatus? Status { get; set; }
    public decimal? Budget { get; set; }
    public int? ClientId { get; set; }
    [ForeignKey("ClientId")]
    public Client? Client { get; set; }
    public ICollection<WorkLog> WorkLogs { get; set; } = new List<WorkLog>();
}
