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
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>()
            .HasMany(u => u.Notes)
            .WithOne(n => n.User)
            .HasForeignKey(n => n.UserId)
            .OnDelete(DeleteBehavior.Cascade); 
    }
    
    public DbSet<Note> Notes => Set<Note>();
    public DbSet<User> Users => Set<User>();
}
