using Microsoft.EntityFrameworkCore;
using projectmanager.Models;

namespace projectmanager.Data;

public class ProjectManagerContext : DbContext
{
    public ProjectManagerContext(DbContextOptions<ProjectManagerContext> options) : base(options) { }

    public DbSet<Client> Clients { get; set; }
    public DbSet<Project> Projects { get; set; }
    public DbSet<WorkLog> WorkLogs { get; set; }
}
