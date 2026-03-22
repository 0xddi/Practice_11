namespace Practice11;

using Microsoft.EntityFrameworkCore;

public class DataContext : DbContext
{
    // For testing
    public DataContext(DbContextOptions<DataContext> options) : base(options)
    {
    }
    
    public DataContext()
    {
    }
    
    
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlite("Data Source=app.db");
        }
        base.OnConfiguring(optionsBuilder);
    }
    
    public DbSet<Note> Notes => Set<Note>();
}
