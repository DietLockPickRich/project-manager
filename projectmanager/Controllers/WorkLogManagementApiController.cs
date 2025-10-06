using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.JsonPatch.Operations;
using Microsoft.AspNetCore.Mvc;
using projectmanager.Data;
using projectmanager.Models;
namespace projectmanager.Controllers
{
    [Route("api/worklogs")]
    [ApiController]
    public class WorkLogManagementApiController : ControllerBase
    {
        private readonly ProjectManagerContext _context;

        public WorkLogManagementApiController(ProjectManagerContext context)
        {
            _context = context;
        }

        [HttpPost]
        [Produces("application/json")]
        public async Task<IActionResult> CreateNewWorkLog([FromBody] WorkLog worklog)
        {
            if (ModelState.IsValid)
            {
                _context.Add(worklog);
                await _context.SaveChangesAsync();
                return CreatedAtAction(nameof(GetWorklogById), new { id = worklog.Id }, worklog);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("{id:int}", Name = "GetWorklogById")]
        [Produces("application/json")]
        public async Task<IActionResult> GetWorklogById(int id)
        {
            var worklog = await _context.WorkLogs.FindAsync(id);

            if (worklog == null)
            {
                return NotFound();
            }

            return Ok(worklog);
        }
        
        [HttpPatch]
        [Route("{id}")]
        [Produces("application/json")]
        // maybe abstract stuff away, because both HttpPatches (Client and Project) are similar
        public async Task<IActionResult> EditWorkLogDetails([FromBody] JsonPatchDocument<WorkLog> patchDoc, int id)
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

            var existingWorkLog = await _context.WorkLogs.FindAsync(id);
            if (existingWorkLog == null)
            {
                return NotFound();
            }

            patchDoc.ApplyTo(existingWorkLog, error =>
            {
                ModelState.AddModelError(string.Empty, error.ErrorMessage);
            });

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            await _context.SaveChangesAsync();

            return Ok(existingWorkLog);
        }

        [HttpDelete]
        [Route("{id}")]
        [Produces("application/json")]
        public async Task<IActionResult> DeleteWorkLog(int id)
        {
            var existingWorkLog = await _context.WorkLogs.FindAsync(id);
            if (existingWorkLog == null)
            {
                return NotFound();
            }

            _context.WorkLogs.Remove(existingWorkLog);
            return Ok($"Successfully deleted {existingWorkLog}");
        }
    }
}
