using CombinationApi.Models;
using Microsoft.EntityFrameworkCore;

namespace CombinationApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<ExpandedItem> ExpandedItems { get; set; }
        public DbSet<Combination> Combinations { get; set; }
        public DbSet<Response> Responses { get; set; }
    }
}
