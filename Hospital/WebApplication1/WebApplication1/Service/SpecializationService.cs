using WebApplication1.Models;

namespace WebApplication1.Service
{
    public class SpecializationService
    {
        private readonly ProductDbContext _context;

        public SpecializationService(ProductDbContext context)
        {
            _context = context;
        }

        public List<Specialization> GetAll() =>
             _context.Specializations.ToList();

        public Specialization? GetById(int id) =>
            _context.Specializations.FirstOrDefault(s => s.Id == id);

        public void Add(Specialization specialization)
        {
            _context.Specializations.Add(specialization);
            _context.SaveChanges();
        }

        public bool Update(Specialization specialization)
        {
            Specialization? foundSpec = GetById(specialization.Id);
            if (foundSpec is null)
                return false;

            foundSpec.Name = specialization.Name;

            _context.SaveChanges(); 
            return true;
        }

        public bool Delete(int id)
        {
            Specialization? foundSpec = GetById(id);
            if (foundSpec is null)
                return false;

            _context.Specializations.Remove(foundSpec);
            _context.SaveChanges();
            return true;
        }
    }
}