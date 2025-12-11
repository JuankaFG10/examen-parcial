using Microsoft.AspNetCore.Mvc;
using Examen_Parcial.Models;
using Examen_Parcial.Services;

namespace Examen_Parcial.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservasController : ControllerBase
{
    private readonly ReservaService _reservaService;

    public ReservasController(ReservaService reservaService)
    {
        _reservaService = reservaService;
    }

    // ✅ POST /api/reservas
    [HttpPost]
    public async Task<IActionResult> CrearReserva([FromBody] Reserva reserva)
    {
        try
        {
            var id = await _reservaService.CrearReservaAsync(reserva);
            return Ok(new { mensaje = "Reserva creada correctamente", id });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // ✅ GET /api/reservas/mis-reservas
    [HttpGet("mis-reservas")]
    public async Task<IActionResult> MisReservas([FromQuery] string usuarioId)
    {
        var reservas = await _reservaService.ObtenerMisReservasAsync(usuarioId);
        return Ok(reservas);
    }

    // ✅ DELETE /api/reservas/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> CancelarReserva(string id, [FromQuery] string usuarioId)
    {
        try
        {
            await _reservaService.CancelarReservaAsync(id, usuarioId);
            return Ok(new { mensaje = "Reserva cancelada correctamente" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}