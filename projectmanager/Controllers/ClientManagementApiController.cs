using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.JsonPatch.Operations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using projectmanager.Data;
using projectmanager.DTOs;
using projectmanager.Models;

namespace projectmanager.Controllers
{
    [Route("api/Clients")]
    [ApiController]
    public class ClientManagementApiController : ControllerBase
    {
        private readonly ProjectManagerContext _context;

        public ClientManagementApiController(ProjectManagerContext context)
        {
            _context = context;
        }

        //todo: create DTO Classes
        [HttpPost]
        [Produces("application/json")]
        public async Task<IActionResult> CreateNewClient([FromBody] Client client)
        {

            if (ModelState.IsValid)
            {
                _context.Add(client);
                await _context.SaveChangesAsync();
                return CreatedAtAction(nameof(GetClientById), new { id = client.Id }, client);
            }
            else
            {
                // todo: make error more precise
                return BadRequest(ModelState);
            }
        }


        [HttpGet("{id:int}", Name = "GetClientById")]
        [Produces("application/json")]
        public async Task<IActionResult> GetClientById(int id)
        {
            var client = await _context.Clients.FindAsync(id);

            if (client == null)
            {
                return NotFound();
            }

            return Ok(client);
        }

        [HttpGet]
        [Produces("application/json")]
        public async Task<IActionResult> DisplayAllClients()
        {
            var clients = await _context.Clients.Select(client => new ClientWithProjectsDto
            {
                Id = client.Id,
                ClientName = client.ClientName,
                ContactPerson = client.ContactPerson,
                ClientNumber = client.ClientNumber,
                DateAdded = client.DateAdded,
                Projects = client.Projects.Select(project => new ProjectSummaryDto
                {
                    Id = project.Id,
                    ProjectName = project.ProjectName
                }).ToList()
            }).ToListAsync();
            
            return Ok(new { clients });
        }

        //todo: This is probably not needed, because I will switch to polling or websockets.
        // Polling would be more efficient, I guess.
        // I think google does it efficiently on google docs for example.
        // #OverEngineering
        [HttpGet]
        [Route("{id}/projects")]
        [Produces("application/json")]
        public async Task<IActionResult> DisplayProjectsOfClient(int id)
        {
            var projects = await _context.Projects.Where(project => project.ClientId == id).ToListAsync();
            return Ok(new { projects });
        }

        //todo: for some reason it's possible to patch with nothing (e.g.: "") in the field ClientName. Or is that intentional?
        //todo: we get `"status": "InProgress",` but actually I think we should maybe store the enums in the frontend and then assign them accordingly, so we can display `In Progress` instead of then having to display `InProgress` or RegEx something or whatever.
        [HttpPatch]
        [Route("{id}")]
        [Produces("application/json")]
        public async Task<IActionResult> EditClientDetails([FromBody] JsonPatchDocument<Client> patchDoc, int id)
        {
            if (patchDoc == null)
            {
                return BadRequest(ModelState);
            }
            
            //https://learn.microsoft.com/en-us/aspnet/core/web-api/jsonpatch?view=aspnetcore-9.0#mitigating-security-risks
            const int maxOperations = 10;
            if (patchDoc.Operations.Count > maxOperations)
            {
                ModelState.AddModelError("", $"The request exceeds the maximum of {maxOperations} operations.");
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

            var existingClient = await _context.Clients.FindAsync(id);
            if (existingClient == null)
            {
                return NotFound();
            }

            patchDoc.ApplyTo(existingClient, error =>
            {
                ModelState.AddModelError(string.Empty, error.ErrorMessage);
            });

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            await _context.SaveChangesAsync();

            return Ok(existingClient);
        }

        [HttpDelete]
        [Route("{id:int}")]
        [Produces("application/json")]
        //todo: Make it possible to soft delete
        public async Task<IActionResult> DeleteAClient(int id)
        {
            var existingClient = await _context.Clients.FindAsync(id);
            if (existingClient == null)
            {
                return NotFound();
            }

            _context.Clients.Remove(existingClient);
            await _context.SaveChangesAsync();
            return Ok($"Successfully deleted {existingClient.Id} {existingClient.ClientName} {existingClient.ContactPerson} {existingClient.ClientNumber} {existingClient.DateAdded}");
        }
    }
}
