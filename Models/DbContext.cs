using CIDM4390Final.Models;
using Microsoft.EntityFrameworkCore;

namespace CIDM4390Final.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Guestlist> Guestlist => Set<Guestlist>();
}