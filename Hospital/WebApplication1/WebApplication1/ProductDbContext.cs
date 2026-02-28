using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;
namespace WebApplication1
{
    public class ProductDbContext : DbContext
    {

            public ProductDbContext(
            DbContextOptions<ProductDbContext> options)
            : base(options) { }
            public DbSet<Product> Products { get; set; }
            public DbSet<Department> Departments { get; set; }
            public DbSet<Specialization> Specializations { get; set; }
            public DbSet<DoctorsSpecializations> DoctorsSpecializations { get; set; }
    }
    
}
