using MH.Models;
using Microsoft.EntityFrameworkCore;

namespace MH.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {

    }
    public DbSet<User> Users => Set<User>();
}
