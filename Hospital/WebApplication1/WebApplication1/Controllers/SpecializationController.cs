using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
using WebApplication1.Service;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class SpecializationsController : ControllerBase
    {
        private readonly SpecializationService _specializationService;

        public SpecializationsController(SpecializationService specializationService)
        {
            _specializationService = specializationService;
        }

        [HttpGet]
        public ActionResult<List<Specialization>> GetAll()
        {
            return Ok(_specializationService.GetAll());
        }

        [HttpGet("{id}")]
        public ActionResult<Specialization> GetById(int id)
        {
            var specialization = _specializationService.GetById(id);
            if (specialization is null)
                return NotFound("Спеціалізацію не знайдено");

            return Ok(specialization);
        }

        [HttpPost]
        public ActionResult<Specialization> Create(SpecializationDTO dto)
        {
            var newSpec = new Specialization
            {
                Name = dto.Name
            };

            _specializationService.Add(newSpec);
            return Ok(newSpec);
        }

        [HttpPut("{id}")]
        public ActionResult Update(int id, SpecializationDTO dto)
        {
            var specialization = new Specialization
            {
                Name = dto.Name
            };

            if (_specializationService.Update(specialization))
                return Ok(dto);

            return BadRequest("Спеціалізацію не знайдено");
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            if (_specializationService.Delete(id))
                return Ok();

            return NotFound("Спеціалізацію не знайдено");
        }
    }
}