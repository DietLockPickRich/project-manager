using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace projectmanager.Models;
//todo: add Status like ProjectStatus
public class WorkLog
{
    [Key]
    public int Id { get; set; }
    public required string Description { get; set; }
    public required decimal HoursBilled { get; set; }
    public required decimal HourlyRate { get; set; }
    public required DateTime DateOfWork { get; set; }
    public required int ProjectId { get; set; }
    [ForeignKey("ProjectId")]
    public Project? Project { get; set; }

}
