using System.Net.Http.Json;
using projectmanager.Models;
using Microsoft.Extensions.DependencyInjection;
using projectmanager.Data;


namespace projectmanager.IntegrationTests;


public class ClientManagementApiTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;
    private readonly CustomWebApplicationFactory _factory;
    
    public ClientManagementApiTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();


        using (var scope = _factory.Services.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<ProjectManagerContext>();
            // Welp, apparently ExecuteDeleteAsync doesn't work with inMemoryDatabase
            // context.Clients.ExecuteDeleteAsync().Wait();
            var allClients = context.Clients.ToList();
            context.Clients.RemoveRange(allClients);
        }
    }

    private class ClientsApiResponse
    {
        public List<Client> Clients { get; set; }
    }

    private class ProjectsApiResponse
    {
        public List<Project> Projects { get; set; }
    }

    [Fact]
    public async Task CreateNewClient_WithValidData_ReturnsCreatedAndSavesClient()
    {
        // ARRANGE
        var newClient = new Client
        {
            ClientName = "Test Client Inc.",
            ContactPerson = "John Doe",
            ClientNumber = "TC-12345",
            DateAdded = DateTime.UtcNow
        };
        
        var response = await _client.PostAsJsonAsync("/api/Clients", newClient);
        response.EnsureSuccessStatusCode();
        
        Assert.NotNull(response.Headers.Location);
        
        var createdClient = await response.Content.ReadFromJsonAsync<Client>();
        
        Assert.NotNull(createdClient);
        Assert.True(createdClient.Id > 0, "The returned client's ID should be greater than 0.");
        Assert.Equal("Test Client Inc.", createdClient.ClientName);
        
        var clientFromGet = await _client.GetFromJsonAsync<Client>(response.Headers.Location);
        Assert.NotNull(clientFromGet);
        Assert.Equal(createdClient.Id, clientFromGet.Id);
        Assert.Equal("Test Client Inc.", clientFromGet.ClientName);
        
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ProjectManagerContext>();
            var savedClient = await db.Clients.FindAsync(createdClient.Id);

            Assert.NotNull(savedClient);
            Assert.Equal("Test Client Inc.", savedClient.ClientName);
        }
    }
    
    [Fact]
    public async Task GetAllClients_WhenClientsExist_ReturnsOkAndListOfClients()
    {
        var clientToSave = new Client
        {
            ClientName = "Test Client Inc.",
            ContactPerson = "John Doe",
            ClientNumber = "TC-12345",
            DateAdded = DateTime.UtcNow
        };

        using (var scope = _factory.Services.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<ProjectManagerContext>();
            context.Clients.Add(clientToSave);
            await context.SaveChangesAsync();
        }

        var response = await _client.GetAsync("/api/Clients");

        response.EnsureSuccessStatusCode();

        var apiResponse = await response.Content.ReadFromJsonAsync<ClientsApiResponse>();
        Assert.NotNull(apiResponse);

        var firstClient = apiResponse.Clients.FirstOrDefault();
        Assert.NotNull(firstClient);
        Assert.True(firstClient.Id > 0, "The returned client's ID should be greater than 0.");

        Assert.Equal(clientToSave.Id, firstClient.Id);
        Assert.Equal(clientToSave.ClientName, firstClient.ClientName);

    }


    [Fact]
    public async Task GetAllProjectsOfClient()
    {
        var clientToSave = new Client
        {
            ClientName = "Test Client Inc.",
            ContactPerson = "John Doe",
            ClientNumber = "TC-12345",
            DateAdded = DateTime.UtcNow
        };

        var projectToSave = new Project
        {
            ProjectName = "SomeProject",
            ProjectNumber = "ABC-420",
            Budget = 123,
            ClientId = 1,
            Status = ProjectStatus.NotStarted
        };

        using (var scope = _factory.Services.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<ProjectManagerContext>();
            context.Clients.Add(clientToSave);
            context.Projects.Add(projectToSave);
            await context.SaveChangesAsync();
        }

        var response = await _client.GetAsync($"/api/clients/1/projects");

        response.EnsureSuccessStatusCode();

        var apiResponse = await response.Content.ReadFromJsonAsync<ProjectsApiResponse>();
        Assert.NotNull(apiResponse);

        var firstProject = apiResponse.Projects.FirstOrDefault();
        Assert.NotNull(firstProject);
        Assert.True(firstProject.Id > 0, "The returned client's ID should be greater than 0.");

        Assert.Equal(projectToSave.Id, firstProject.Id);
        Assert.Equal(projectToSave.ClientId, firstProject.ClientId);

    }
}