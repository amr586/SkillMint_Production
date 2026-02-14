
using Microsoft.EntityFrameworkCore;
using SkillMint.Domain.Entities;

namespace SkillMint.Persistence;

public class AppDbContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<Subscription> Subscriptions { get; set; }
    public DbSet<GeneratedBusiness> GeneratedBusinesses { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }
}
