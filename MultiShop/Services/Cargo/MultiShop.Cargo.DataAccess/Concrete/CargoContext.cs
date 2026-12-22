using Microsoft.EntityFrameworkCore;
using MultiShop.Cargo.Entity.Abstract;
using MultiShop.Cargo.Entity.Concrete;
using System.Reflection;

namespace MultiShop.Cargo.DataAccess.Concrete;

public class CargoContext : DbContext
{
    public CargoContext(DbContextOptions<CargoContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
            {
                var method = typeof(CargoContext).GetMethod(nameof(SoftDeleteFilter), BindingFlags.Static | BindingFlags.NonPublic)!.MakeGenericMethod(entityType.ClrType);
                method.Invoke(null, new object[] { modelBuilder });
            }
        }
    }


    private static void SoftDeleteFilter<TEntity>(ModelBuilder modelBuilder) where TEntity : BaseEntity
    {
        modelBuilder.Entity<TEntity>().HasQueryFilter(x => !x.IsDeleted);
    }

    public DbSet<CargoCompany> CargoCompanies { get; set; }
    public DbSet<CargoCustomer> CargoCustomers { get; set; }
    public DbSet<CargoDetail> CargoDetails { get; set; }
    public DbSet<CargoOperation> CargoOperations { get; set; }
}
