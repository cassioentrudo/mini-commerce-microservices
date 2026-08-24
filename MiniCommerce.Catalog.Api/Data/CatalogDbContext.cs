using Microsoft.EntityFrameworkCore;
using MiniCommerce.Catalog.Api.Entities;

namespace MiniCommerce.Catalog.Api.Data;

public class CatalogDbContext : DbContext
{
    public CatalogDbContext(DbContextOptions<CatalogDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();
}