using Microsoft.AspNetCore.Mvc;
using Examen_Parcial.Models;
using Examen_Parcial.Services;

namespace Examen_Parcial.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PrestamosController : ControllerBase
{
    private readonly PrestamoService _prestamoService;

    public PrestamosController(PrestamoService prestamoService)
    {
        _prestamoService = prestamoService;
    }

    // ✅ POST /api/prestamos (crear préstamo)
    [HttpPost]
    public async Task<IActionResult> CrearPrestamo([FromBody] Prestamo prestamo)
    {
        try
        {
            var id = await _prestamoService.CrearPrestamoAsync(prestamo);
            return Ok(new { mensaje = "Préstamo creado correctamente", id });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // ✅ PUT /api/prestamos/{id}/devolver (devolver libro)
    [HttpPut("{id}/devolver")]
    public async Task<IActionResult> DevolverPrestamo(string id)
    {
        try
        {
            await _prestamoService.DevolverPrestamoAsync(id);
            return Ok(new { mensaje = "Préstamo devuelto correctamente" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}