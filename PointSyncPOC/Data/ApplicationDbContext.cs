using Microsoft.EntityFrameworkCore;
using PointSyncPOC.Models;

namespace PointSyncPOC.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<WorkItem> WorkItems { get; set; }
    }
}
