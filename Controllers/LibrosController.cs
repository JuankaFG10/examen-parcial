using Microsoft.AspNetCore.Mvc;
using Examen_Parcial.Models;
using Examen_Parcial.Services;

namespace Examen_Parcial.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LibrosController : ControllerBase
{
    private readonly LibrosService _librosService;

    public LibrosController(LibrosService librosService)
    {
        _librosService = librosService;
    }

    // ✅ Crear libro (solo admin o bibliotecario)
    [HttpPost]
    public async Task<IActionResult> CrearLibro([FromBody] Libros libro)
    {
        try
        {
            var id = await _librosService.CrearLibroAsync(libro);
            return Ok(new { mensaje = "Libro agregado correctamente", id });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // ✅ Listar libros con filtros
    [HttpGet]
    public async Task<IActionResult> ObtenerLibros(
        [FromQuery] string categoria,
        [FromQuery] string autor,
        [FromQuery] string disponibilidad)
    {
        var libros = await _librosService.ObtenerLibrosAsync(categoria, autor, disponibilidad);
        return Ok(libros);
    }

    // ✅ Actualizar libro
    [HttpPut("{id}")]
    public async Task<IActionResult> ActualizarLibro(string id, [FromBody] Libros libro)
    {
        try
        {
            await _librosService.ActualizarLibroAsync(id, libro);
            return Ok(new { mensaje = "Libro actualizado correctamente" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // ✅ Eliminar libro
    [HttpDelete("{id}")]
    public async Task<IActionResult> EliminarLibro(string id)
    {
        try
        {
            await _librosService.EliminarLibroAsync(id);
            return Ok(new { mensaje = "Libro eliminado correctamente" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
