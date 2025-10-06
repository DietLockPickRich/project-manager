using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.JsonPatch.Operations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using projectmanager.Data;
using projectmanager.DTOs;
using projectmanager.Models;

namespace projectmanager.Controllers
{
    [Route("api/Projects")]
    [ApiController]
    public class ProjectManagementApiController : ControllerBase
    {
        private readonly ProjectManagerContext _context;

        public ProjectManagementApiController(ProjectManagerContext context)
        {
            _context = context;
        }

        [HttpPost]
        [Produces("application/json")]
        public async Task<IActionResult> CreateNewProject([FromBody] Project project)
        {
            if (ModelState.IsValid)
            {
                _context.Add(project);
                await _context.SaveChangesAsync();
                return Ok(new { project });
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        
        [HttpGet]
        [Produces("application/json")]
        public async Task<IActionResult> DisplayAllProjects()
        {
            /*var projects = await _context.Projects.ToListAsync();*/
            var projects = await _context.Projects.Select(project => new ProjectDto
            {
                Id = project.Id,
                ProjectName = project.ProjectName,
                ProjectNumber = project.ProjectNumber,
                ClientName = project.Client != null ? project.Client.ClientName : "N/A",
                Status = project.Status,
                HoursTotal = project.WorkLogs.Sum(worklog => worklog.HoursBilled),
                Budget = project.Budget
            }).ToListAsync();
            return Ok(new { projects });
        }

        [HttpGet]
        [Route("{id:int}")]
        [Produces("application/json")]
        public async Task<IActionResult> DisplayProjectDetails(int id)
        {
            var project = await _context.Projects
                .Include(project => project.Client)
                .Include(project => project.WorkLogs)
                .Where(project => project.Id == id)
                .Select(project => new ProjectDetailDto
                {
                    Id = project.Id,
                    ClientName = project.Client != null ? project.Client.ClientName : "N/A",
                    ProjectNumber = project.ProjectNumber,
                    ProjectName = project.ProjectName,
                    Status = project.Status,
                    Budget = project.Budget,
                    TotalHoursBilled = project.WorkLogs.Sum(worklog => worklog.HoursBilled),
                    TotalAmountBilled = project.WorkLogs.Sum(worklog => worklog.HourlyRate * worklog.HoursBilled),
                    WorkLogs = project.WorkLogs.Select(worklog => new WorkLogSummaryDto
                    {
                        Id = worklog.Id,
                        DateOfWork = worklog.DateOfWork,
                        Description = worklog.Description,
                        HoursBilled = worklog.HoursBilled,
                        HourlyRate = worklog.HourlyRate
                    }).OrderByDescending(worklog => worklog.DateOfWork).ToList()
                }).FirstOrDefaultAsync();

            if (project == null)
            {
                return NotFound();
            }
            return Ok(new {project});
        }

        [HttpPatch]
        [Route("{id}")]
        [Produces("application/json")]
        // maybe abstract stuff away, because both HttpPatches (Client and Project) are similar
        public async Task<IActionResult> EditProjectDetails([FromBody] JsonPatchDocument<Project> patchDoc, int id)
        {
            if (patchDoc == null)
            {
                return BadRequest(ModelState);

            }

            //https://learn.microsoft.com/en-us/aspnet/core/web-api/jsonpatch?view=aspnetcore-9.0#mitigating-security-risks
            const int MaxOperations = 10;
            if (patchDoc.Operations.Count > MaxOperations)
            {
                ModelState.AddModelError("", $"The request exceeds the maximum of {MaxOperations} operations.");
                return BadRequest(ModelState);
            }

            foreach (var op in patchDoc.Operations)
            {
                if (op.OperationType != OperationType.Remove && op.OperationType != OperationType.Replace)
                {
                    ModelState.AddModelError("op", "This operation is not supported.");
                    return BadRequest(ModelState);
                }
            }

            var existingProject = await _context.Projects.FindAsync(id);
            if (existingProject == null)
            {
                return NotFound();
            }

            patchDoc.ApplyTo(existingProject, error =>
            {
                ModelState.AddModelError(string.Empty, error.ErrorMessage);
            });

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            await _context.SaveChangesAsync();

            return Ok(existingProject);
        }

        [HttpDelete]
        [Route("{id}")]
        [Produces("application/json")]
        public async Task<IActionResult> DeleteProject(int id)
        {
            var existingProject = await _context.Projects.FindAsync(id);
            if (existingProject == null)
            {
                return NotFound();
            }

            _context.Projects.Remove(existingProject);
            return Ok($"Successfully deleted {existingProject}");
        }
    }
}
