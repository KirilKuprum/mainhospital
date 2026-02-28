using WebApplication1.Models;

namespace WebApplication1.Service
{
    public class DepartmentService
    {
        private readonly ProductDbContext _context;

        public DepartmentService(ProductDbContext context)
        {
            _context = context;
            
        }

        public List<Department> GetAll() =>
             _context.Departments.ToList();

        public Department? GetById(int id) =>
            _context.Departments.FirstOrDefault(d => d.Id == id);

        public void Add(Department department)
        {
            _context.Departments.Add(department);
            _context.SaveChanges();
        }

        public bool Update(Department department)
        {
            Department? foundDept = GetById(department.Id);
            if (foundDept is null)
                return false;

            foundDept.Name = department.Name;

            _context.SaveChanges(); 
            return true;
        }

        public bool Delete(int id)
        {
            Department? foundDept = GetById(id);
            if (foundDept is null)
                return false;

            _context.Departments.Remove(foundDept);
            _context.SaveChanges(); 
            return true;
        }
    }
}