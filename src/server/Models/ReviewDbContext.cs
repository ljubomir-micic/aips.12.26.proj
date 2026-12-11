namespace Server.Models;

public class ReviewDbContext : DbContext
{
    // DbSet kolekcije!

    public ReviewDbContext(DbContextOptions<ReviewDbContext> options) : base(options)
    {
        
    }
}
