namespace projectmanager.DTOs;

public class ClientWithProjectsDto
{
    public int Id { get; set; }
    public required string ClientName { get; set; }
    public string? ContactPerson { get; set; }
    public required string ClientNumber { get; set; }
    public DateTime DateAdded { get; set; }
    public required List<ProjectSummaryDto> Projects { get; set; }
}