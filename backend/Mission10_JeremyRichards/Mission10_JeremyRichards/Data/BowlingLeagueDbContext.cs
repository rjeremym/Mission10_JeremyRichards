using Microsoft.EntityFrameworkCore;

namespace Mission10_JeremyRichards.Data
{
    // talks to BowlingLeague.sqlite, exposes Bowlers + Teams
    public class BowlingLeagueDbContext: DbContext
    {
        public BowlingLeagueDbContext(DbContextOptions<BowlingLeagueDbContext> options)
            : base(options)
        {
        }

        // used to query those tables
        public DbSet<Bowler> Bowlers { get; set; }
        public DbSet<Team> Teams { get; set; }
    }
}
