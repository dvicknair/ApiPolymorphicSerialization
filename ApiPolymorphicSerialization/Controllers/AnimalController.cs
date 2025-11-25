using ApiPolymorphicSerialization.Models;
using Microsoft.AspNetCore.Mvc;

namespace ApiPolymorphicSerialization.Controllers
{
    [ApiController]
    [Route("[controller]/[Action]")]
    public class AnimalController : ControllerBase
    {
        private static readonly List<Animal> _animals = new()
        {
            new Dog { Name = "Fido", Toy = "Ball" },
            new Cat { Name = "Whiskers", LitterBox = "Clumping" }
        };

        [HttpGet]
        public IEnumerable<Animal> Get()
        {
            return _animals;
        }

        [HttpGet("{name}")]
        public ActionResult<Animal> GetByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return BadRequest("Name must be provided.");

            var animal = _animals.FirstOrDefault(a => string.Equals(a.Name, name, System.StringComparison.OrdinalIgnoreCase));
            if (animal is null)
                return NotFound();

            return Ok(animal);
        }
    }
}
