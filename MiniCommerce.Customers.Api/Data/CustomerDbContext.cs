using Microsoft.EntityFrameworkCore;
using MiniCommerce.Customers.Api.Entities;

namespace MiniCommerce.Customers.Api.Data
{
    public class CustomerDbContext : DbContext
    {
        public CustomerDbContext(DbContextOptions<CustomerDbContext> options)
            : base(options)
        {
           
        }

        public DbSet<Customer> Customers => Set<Customer>();
    }
}
