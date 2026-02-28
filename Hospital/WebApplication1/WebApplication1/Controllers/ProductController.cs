using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;
using WebApplication1.Service;
using static WebApplication1.Models.Product;
namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly ProductService _productService;
        private readonly ProductDbContext _context;
        public ProductsController(ProductService productService, ProductDbContext context)
        {
            _productService = productService;
            _context = context;
        }

        [HttpGet]
        public ActionResult<List<Product>> GetProducts()
        {
            return Ok(_productService.GetAll());
        }
        [HttpGet("salary-above/{value}")]
        public IActionResult GetSalaryAbove(decimal value)
        {
            if (value <= 0) return BadRequest("Значення має бути додатним");
            var products = _context.Products.ToList();
            var depts = _context.Departments.ToList();
            var specs = _context.Specializations.ToList();
            var links = _context.DoctorsSpecializations.ToList();

            var result = products.Where(p => p.Salary > value).Select(p => new {
                id = p.Id,
                name = p.Name,
                salary = p.Salary,
                premium = p.Premium,
                departmentId = p.DepartmentID,
                departmentName = depts.FirstOrDefault(d => d.Id == p.DepartmentID)?.Name,
                specializations = links.Where(ds => ds.DoctorId == p.Id)
                    .Select(ds => specs.FirstOrDefault(s => s.Id == ds.SpecializationId)?.Name).ToList()
            }).ToList();

            if (!result.Any()) return NotFound("Лікарів не знайдено");
            return Ok(result);
        }

        [HttpGet("by-department/{departmentId}")]
        public IActionResult GetByDepartment(int departmentId)
        {
            if (departmentId <= 0) return BadRequest("Невірний ID відділення");
            var products = _context.Products.Where(p => p.DepartmentID == departmentId).ToList();
            var deptName = _context.Departments.FirstOrDefault(d => d.Id == departmentId)?.Name;
            var specs = _context.Specializations.ToList();
            var links = _context.DoctorsSpecializations.ToList();

            var result = products.Select(p => new {
                id = p.Id,
                name = p.Name,
                salary = p.Salary,
                premium = p.Premium,
                departmentId = p.DepartmentID,
                departmentName = deptName,
                specializations = links.Where(ds => ds.DoctorId == p.Id)
                    .Select(ds => specs.FirstOrDefault(s => s.Id == ds.SpecializationId)?.Name).ToList()
            }).ToList();

            if (!result.Any()) return NotFound("Відділення порожнє або не існує");
            return Ok(result);
        }

        [HttpGet("by-specialization/{specializationId}")]
        public IActionResult GetBySpecialization(int specializationId)
        {
            if (specializationId <= 0) return BadRequest("Невірний ID спеціалізації");
            var links = _context.DoctorsSpecializations.Where(ds => ds.SpecializationId == specializationId).ToList();
            var doctorIds = links.Select(ds => ds.DoctorId).ToList();
            var products = _context.Products.Where(p => doctorIds.Contains(p.Id)).ToList();
            var depts = _context.Departments.ToList();
            var specs = _context.Specializations.ToList();
            var allLinks = _context.DoctorsSpecializations.ToList();

            var result = products.Select(p => new {
                id = p.Id,
                name = p.Name,
                salary = p.Salary,
                premium = p.Premium,
                departmentId = p.DepartmentID,
                departmentName = depts.FirstOrDefault(d => d.Id == p.DepartmentID)?.Name,
                specializations = allLinks.Where(ds => ds.DoctorId == p.Id)
                    .Select(ds => specs.FirstOrDefault(s => s.Id == ds.SpecializationId)?.Name).ToList()
            }).ToList();

            if (!result.Any()) return NotFound("Лікарів із цією спеціалізацією не знайдено");
            return Ok(result);
        }

        [HttpGet("/api/specializations/with-doctor-count")]
        public IActionResult GetSpecializationsCount()
        {
            var specs = _context.Specializations.ToList();
            var links = _context.DoctorsSpecializations.ToList();

            var result = specs.Select(s => new {
                id = s.Id,
                name = s.Name,
                doctorCount = links.Count(ds => ds.SpecializationId == s.Id)
            }).ToList();

            if (!result.Any()) return NotFound("Спеціалізацій не знайдено");
            return Ok(result);
        }

        [HttpGet("/api/departments/statistics")]
        public IActionResult GetDepartmentsStatistics()
        {
            var depts = _context.Departments.ToList();
            var prods = _context.Products.ToList();

            var result = depts.Select(d => {
                var deptProds = prods.Where(p => p.DepartmentID == d.Id).ToList();
                return new
                {
                    id = d.Id,
                    name = d.Name,
                    totalExpenses = deptProds.Sum(p => p.Salary + p.Premium),
                    averageSalary = deptProds.Any() ? deptProds.Average(p => p.Salary) : 0,
                    doctorCount = deptProds.Count
                };
            }).ToList();

            if (!result.Any()) return NotFound("Дані відсутні");
            return Ok(result);
        }

        [HttpGet("/api/departments/{departmentId}/above-average")]
        public IActionResult GetAboveAverage(int departmentId)
        {
            var deptProds = _context.Products.Where(p => p.DepartmentID == departmentId).ToList();
            if (!deptProds.Any()) return NotFound("Відділення порожнє");

            var average = deptProds.Average(p => p.Salary);
            var depts = _context.Departments.ToList();
            var specs = _context.Specializations.ToList();
            var links = _context.DoctorsSpecializations.ToList();

            var result = deptProds.Where(p => p.Salary > average).Select(p => new {
                id = p.Id,
                name = p.Name,
                salary = p.Salary,
                premium = p.Premium,
                departmentId = p.DepartmentID,
                departmentName = depts.FirstOrDefault(d => d.Id == p.DepartmentID)?.Name,
                specializations = links.Where(ds => ds.DoctorId == p.Id)
                    .Select(ds => specs.FirstOrDefault(s => s.Id == ds.SpecializationId)?.Name).ToList()
            }).ToList();

            return Ok(result);
        }

        [HttpGet("/api/departments/with-specializations")]
        public IActionResult GetDepartmentsWithSpecs()
        {
            var depts = _context.Departments.ToList();
            var prods = _context.Products.ToList();
            var links = _context.DoctorsSpecializations.ToList();
            var specs = _context.Specializations.ToList();

            var result = depts.Select(d => new {
                id = d.Id,
                name = d.Name,
                specializations = prods.Where(p => p.DepartmentID == d.Id)
                    .SelectMany(p => links.Where(l => l.DoctorId == p.Id).Select(l => l.SpecializationId))
                    .Distinct()
                    .Select(sId => specs.FirstOrDefault(s => s.Id == sId)?.Name)
                    .Where(n => n != null).ToList()
            }).ToList();

            if (!result.Any()) return NotFound("Дані не знайдено");
            return Ok(result);
        }

        [HttpGet("details")]
        public IActionResult GetDetailedProducts()
        {
            var result = _context.Products.Select(p => new
            {
                id = p.Id,
                name = p.Name,
                salary = p.Salary,
                premium = p.Premium,
                departmentId = p.DepartmentID,
                departmentName = _context.Departments
                    .Where(d => d.Id == p.DepartmentID)
                    .Select(d => d.Name)
                    .FirstOrDefault(),
                specializations = _context.DoctorsSpecializations
                    .Where(ds => ds.DoctorId == p.Id)
                    .Join(_context.Specializations,
                          ds => ds.SpecializationId,
                          s => s.Id,
                          (ds, s) => new
                          {
                              id = s.Id,
                              name = s.Name
                          })
                    .ToList()
            }).ToList();

            return Ok(result);
        }
        [HttpGet("paged/{page}")]
        public ActionResult<PagedResult<Product>> GetUsersPaged(int page, int size = 2)
        {
            var products = _productService.GetAll();
            if (page > products.Count / size || page < 1)
            {
                return BadRequest("Page number is incorrect");
            }
            if (size > products.Count || size < 1)
            {
                return BadRequest("Page size is incorrect");
            }
            PagedResult<Product> result = new PagedResult<Product>
            {
                Items = products.GetRange((page - 1) * size, size),
                TotalCount = products.Count,
                Page = page,
                PagesCount = products.Count / size,
                PageSize = size
            };
            return Ok(result);
        }

        [HttpGet("{id}")]
        public ActionResult<Product> GetProductById(int id)
        {
            Product? product = _productService.GetById(id);
            if (product is null)
                return NotFound("Товар не знайдено");
            return Ok(product);
        }

        [HttpDelete("{id}")]
        public ActionResult DeleteUser(int id)
        {
            if (_productService.Delete(id))
                return Ok();
            else
                return NotFound("Товар не знайдено");

        }
        [HttpPost]
        public ActionResult<ProductDTO> CreateProduct(ProductDTO newProductDTO)
        {
            var newProduct = new Product
            {
                Name = newProductDTO.Name,
                Premium = newProductDTO.Premium,
                Salary = newProductDTO.Salary,
                DepartmentID = newProductDTO.DepartmentID
            };

            _productService.Add(newProduct);

            if (newProductDTO.SpecializationIds != null && newProductDTO.SpecializationIds.Any())
            {
                foreach (var specId in newProductDTO.SpecializationIds)
                {
                    _context.DoctorsSpecializations.Add(new DoctorsSpecializations
                    {
                        DoctorId = newProduct.Id, 
                        SpecializationId = specId
                    });
                }
                _context.SaveChanges();
            }

            return Ok(newProduct);
        }
        [HttpPost("{doctorId}/add-specialization/{specId}")]
        public IActionResult AddSpecializationToDoctor(int doctorId, int specId)
        {
            bool alreadyExists = _context.DoctorsSpecializations
                .Any(ds => ds.DoctorId == doctorId && ds.SpecializationId == specId);

            if (alreadyExists)
                return BadRequest("Цей лікар вже має таку спеціалізацію");

            var link = new DoctorsSpecializations
            {
                DoctorId = doctorId,
                SpecializationId = specId
            };

            _context.DoctorsSpecializations.Add(link);
            _context.SaveChanges();

            return Ok("Спеціалізацію успішно додано лікарю");
        }
        [HttpPut("{id}")]
        public ActionResult PutProduct(int id, ProductDTO productDTO)
        {
            var product = new Product
            {
                Id = id,
                Name = productDTO.Name,
                Premium = productDTO.Premium,
                Salary = productDTO.Salary,
                DepartmentID= productDTO.DepartmentID

            };
            if (_productService.Update(product))
                return Ok(productDTO);
            else
                return BadRequest("Товар не знайдено");

        }
    }
}
