using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MiApiCrud
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductosController(IProductoService service) : ControllerBase
    {
        [HttpGet]
        public IEnumerable<Producto> Get() => service.ObtenerTodos();


        [HttpGet("{id}")]
        public ActionResult<Producto> Get(int id)
        {
            var p = service.ObtenerPorId(id);
            if (p is null) return NotFound();
            return p;
        }

        [HttpPost]
        public IActionResult Post(Producto p)
        {
            service.Agregar(p);
            return CreatedAtAction(nameof(Get), new { id = p.Id }, p);
        }

        [HttpPut]
        public IActionResult Put(Producto p) {
            var existing = service.ObtenerPorId(p.Id);
            if (existing is null) return NotFound();
            service.Actualizar(p);
            return NoContent();
        }
    }
}
