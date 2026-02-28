using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
using WebApplication1.Service;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class DepartmentController : ControllerBase
    {
        private readonly DepartmentService _departmentService;

        public DepartmentController(DepartmentService departmentService)
        {
            _departmentService = departmentService;
        }

        [HttpGet]
        public ActionResult<List<Department>> GetAll()
        {
            return Ok(_departmentService.GetAll());
        }

        [HttpGet("{id}")]
        public ActionResult<Department> GetById(int id)
        {
            var department = _departmentService.GetById(id);
            if (department is null)
                return NotFound("Департамент не знайдено");

            return Ok(department);
        }

        [HttpPost]
        public ActionResult<Department> Create(Department department)
        {
            _departmentService.Add(department);
            return Ok(department);
        }

        [HttpPut("{id}")]
        public ActionResult Update(int id, Department department)
        {
            department.Id = id;

            if (_departmentService.Update(department))
                return Ok(department);

            return BadRequest("Не вдалося оновити департамент (можливо, ID не існує)");
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            if (_departmentService.Delete(id))
                return Ok();

            return NotFound("Департамент для видалення не знайдено");
        }
    }
}