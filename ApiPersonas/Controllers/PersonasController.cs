using ApiPersonas.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiPersonas.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonasController : ControllerBase
    {
        private List<Persona> personas;

        public PersonasController()
        {
            this.personas = new List<Persona>
            {
                new Persona
                {
                    IdPersona = 1, Nombre = "Lucia",
                    Email = "lucia@gmail.com", Edad = 22
                },
                new Persona
                {
                    IdPersona = 2, Nombre = "Antonia",
                    Email = "antonia@gmail.com", Edad = 42
                },
                new Persona
                {
                    IdPersona = 3, Nombre = "Juan",
                    Email = "juan@gmail.com", Edad = 2
                }
            };
        }

        [HttpGet]
        public ActionResult<List<Persona>> Get()
        {
            return this.personas;
        }

        [HttpGet("{id:int}")]
        public ActionResult<Persona> Find(int id)
        {
            return this.personas.FirstOrDefault(x => x.IdPersona == id);
        }
    }
}
