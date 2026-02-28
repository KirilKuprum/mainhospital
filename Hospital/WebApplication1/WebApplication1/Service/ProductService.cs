using WebApplication1.Models;
namespace WebApplication1.Service
{
    public class ProductService
    {
        private readonly ProductDbContext _context;
        public ProductService(ProductDbContext context)
        {
            _context = context;
            _context.Database.EnsureCreated();
            if (!_context.Departments.Any())
            {
                _context.Departments.AddRange(
                    new Department { Name = "Хірургія" }, 
                    new Department { Name = "Травматологія" }, 
                    new Department { Name = "Психіатрія" }, 
                    new Department { Name = "Кардіологія" } 
                );
                _context.SaveChanges();
            }
            if (!_context.Specializations.Any())
            {
                _context.Specializations.AddRange(
                    new Specialization { Name = "Хірург" }, 
                    new Specialization { Name = "Лор" }, 
                    new Specialization { Name = "Кардіолог" } 
                );
                _context.SaveChanges();
            }
            if (!_context.Products.Any())
            {
                _context.Products.AddRange(
                    new Product { Name = "Andrij", Premium = 900, Salary = 20000, DepartmentID = 1 },
                    new Product { Name = "Vanja", Premium = 180, Salary = 20000, DepartmentID = 2 }
                );
                _context.SaveChanges();
            }
            if (!_context.DoctorsSpecializations.Any())
            {
                _context.DoctorsSpecializations.AddRange(
                    new DoctorsSpecializations { DoctorId = 1, SpecializationId = 3 },
                    new DoctorsSpecializations { DoctorId = 1, SpecializationId = 1 }
                );
                _context.SaveChanges();
            }
        }
        public List<Product> GetAll() =>
             _context.Products.ToList();

        public Product? GetById(int id) =>
            _context.Products.FirstOrDefault(p => p.Id == id);
        public void Add(Product product)
        {
            _context.Products.Add(product);
            _context.SaveChanges();
        }

        public bool Update(Product product)
        {
            Product? foundProduct = GetById(product.Id);
            if (foundProduct is null)
                return false;
            foundProduct.Name = product.Name;
            foundProduct.Premium = product.Premium;
            foundProduct.Salary = product.Salary;
            foundProduct.DepartmentID = product.DepartmentID;
            _context.SaveChanges();
            return true;
        }
        public bool Delete(int id)
        {
            Product? foundProduct = GetById(id);
            if (foundProduct is null)
                return false;
            _context.Products.Remove(foundProduct);
            _context.SaveChanges();
            return true;
        }
    }
}
