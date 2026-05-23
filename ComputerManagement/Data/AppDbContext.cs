using ComputerManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace ComputerManagement.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Component> Components => Set<Component>();
    public DbSet<ComponentManufacturer> ComponentManufacturers => Set<ComponentManufacturer>();
    public DbSet<ComponentType> ComponentTypes => Set<ComponentType>();
    public DbSet<Pc> Pcs => Set<Pc>();
    public DbSet<PcComponent> PcComponents => Set<PcComponent>();
}
