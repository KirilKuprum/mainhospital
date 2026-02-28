namespace WebApplication1.Models
{
    public class Specialization
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public Specialization() { }
        public Specialization(int id, SpecializationDTO specializationData)
        {
            Id = id;
            Name = specializationData.Name;
        }
    }
    public class SpecializationDTO
    {
        public string Name { get; set; }
    }

}
