using Microsoft.EntityFrameworkCore;
using CareerBotAPI_full.Models;

namespace CareerBotAPI_full.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

        public DbSet<UserProfile> UserProfiles { get; set; }
        public DbSet<Recommendation> Recommendations { get; set; }
    }
}
