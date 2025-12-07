using MedChart.API.Enterprise;
using Library.MedChart.Models;
using Microsoft.AspNetCore.Mvc;

namespace MedChart.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PhysicianController : ControllerBase
    {
        private readonly ILogger<PhysicianController> _logger;

        public PhysicianController(ILogger<PhysicianController> logger)
        {
            _logger = logger;
        }

        [HttpGet]
        public IEnumerable<Physician> Get([FromQuery] string? q = null)
        {
            var ec = new PhysicianEC();
            return string.IsNullOrWhiteSpace(q) ? ec.GetPhysicians() : ec.Search(q);
        }

        [HttpGet("{id}")]
        public Physician? GetById(int id)
        {
            return new PhysicianEC().GetById(id);
        }

        [HttpDelete("{id}")]
        public Physician? Delete(int id)
        {
            return new PhysicianEC().Delete(id);
        }

        [HttpPost]
        public Physician? AddOrUpdate([FromBody] Physician physician)
        {
            return new PhysicianEC().AddOrUpdate(physician);
        }

        

    }
}
