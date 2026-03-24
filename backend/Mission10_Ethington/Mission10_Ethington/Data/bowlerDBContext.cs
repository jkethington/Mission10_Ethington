using Microsoft.EntityFrameworkCore;

namespace Mission10_Ethington.Data
{
    public class bowlerDBContext : DbContext
    {
        public bowlerDBContext(DbContextOptions<bowlerDBContext> options) : base(options)
        {
        }

        public DbSet<bowlerData> Bowlers { get; set; } = null!;
        public DbSet<Team> Teams { get; set; } = null!;
    }
}
