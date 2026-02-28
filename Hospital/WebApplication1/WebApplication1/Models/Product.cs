using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class Product
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Premium { get; set; }
        public decimal Salary { get; set; }
        public int DepartmentID { get; set; }
        public Product() { }
        public Product(int id, ProductDTO productData)
        {
            Id = id;
            Name = productData.Name;
            Premium = productData.Premium;
            Salary = productData.Salary;
            DepartmentID = productData.DepartmentID;
    }
        public class ProductDTO
        {
            public string Name { get; set; }
            public decimal Premium { get; set; }
            public decimal Salary { get; set; }
            public int DepartmentID { get; set; }
            public List<int> SpecializationIds { get; set; } = new List<int>();
        }
    }
}
