using projectmanager.Models;

namespace projectmanager.DTOs;

public class ProjectDto
{
    public int Id { get; set; }
    public required string ProjectName { get; set; }
    public required string ProjectNumber { get; set; }
    public required string ClientName { get; set; }
    public ProjectStatus? Status { get; set; }
    public decimal HoursTotal { get; set; }
    public decimal? Budget { get; set; }
}