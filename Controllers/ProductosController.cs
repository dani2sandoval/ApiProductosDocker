using ApiProductosDocker.Models;
using Microsoft.AspNetCore.Mvc;

namespace ApiProductosDocker.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductosController : ControllerBase
    {
        private static List<Producto> productos = new List<Producto>
        {
            new Producto { Id = 1, Nombre = "Laptop", Precio = 6500, Stock = 5 },
            new Producto { Id = 2, Nombre = "Mouse", Precio = 85, Stock = 20 },
            new Producto { Id = 3, Nombre = "Teclado", Precio = 250, Stock = 10 }
        };

        [HttpGet]
        public ActionResult<List<Producto>> ObtenerProductos()
        {
            return Ok(productos);
        }

        [HttpGet("{id}")]
        public ActionResult<Producto> ObtenerProductoPorId(int id)
        {
            var producto = productos.FirstOrDefault(p => p.Id == id);

            if (producto == null)
            {
                return NotFound(new { mensaje = "Producto no encontrado" });
            }

            return Ok(producto);
        }

        [HttpPost]
        public ActionResult<Producto> CrearProducto(Producto producto)
        {
            producto.Id = productos.Count + 1;
            productos.Add(producto);

            return CreatedAtAction(nameof(ObtenerProductoPorId), new { id = producto.Id }, producto);
        }

        [HttpPut("{id}")]
        public ActionResult ActualizarProducto(int id, Producto productoActualizado)
        {
            var producto = productos.FirstOrDefault(p => p.Id == id);

            if (producto == null)
            {
                return NotFound(new { mensaje = "Producto no encontrado" });
            }

            producto.Nombre = productoActualizado.Nombre;
            producto.Precio = productoActualizado.Precio;
            producto.Stock = productoActualizado.Stock;

            return Ok(producto);
        }

        [HttpDelete("{id}")]
        public ActionResult EliminarProducto(int id)
        {
            var producto = productos.FirstOrDefault(p => p.Id == id);

            if (producto == null)
            {
                return NotFound(new { mensaje = "Producto no encontrado" });
            }

            productos.Remove(producto);

            return Ok(new { mensaje = "Producto eliminado correctamente" });
        }
    }
}