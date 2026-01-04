using ItemsApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ItemsApi.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Item> Items => Set<Item>();
}
