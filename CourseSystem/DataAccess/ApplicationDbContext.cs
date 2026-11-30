using Microsoft.EntityFrameworkCore;

namespace CourseSystem.DataAccess;

public class ApplicationDbContext : DbContext
{
    // DbSet
    public DbSet<Models.ListItem> ListItems { get; set; }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);

        optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=CourseSystem;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configuration 
    }
}
