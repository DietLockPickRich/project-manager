using projectmanager.Models;

namespace projectmanager.DTOs;

public class ProjectDetailDto
{
    public int Id { get; set; }
    public string ProjectName { get; set; }
    public string? ClientName { get; set; }
    public string ProjectNumber { get; set; }
    public ProjectStatus? Status { get; set; }
    public decimal? Budget { get; set; }
    public decimal TotalHoursBilled { get; set; }
    public decimal TotalAmountBilled { get; set; }
    public List<WorkLogSummaryDto> WorkLogs { get; set; } = [];
}   

public class WorkLogSummaryDto
{
    public int Id { get; set; }
    public DateTime DateOfWork { get; set; }
    public string Description { get; set; }
    public decimal HoursBilled { get; set; }
    public decimal HourlyRate { get; set; }
}