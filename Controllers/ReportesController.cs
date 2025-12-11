using Microsoft.AspNetCore.Mvc;
using Examen_Parcial.Services;

namespace Examen_Parcial.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReportesController : ControllerBase
{
    private readonly ReportesService _reportesService;

    public ReportesController(ReportesService reportesService)
    {
        _reportesService = reportesService;
    }

    // ✅ GET /api/reportes/usuarios-morosos
    [HttpGet("usuarios-morosos")]
    public async Task<IActionResult> UsuariosMorosos()
    {
        var data = await _reportesService.UsuariosMorososAsync();
        return Ok(data);
    }

    // ✅ GET /api/reportes/libros-populares
    [HttpGet("libros-populares")]
    public async Task<IActionResult> LibrosPopulares()
    {
        var data = await _reportesService.LibrosPopularesAsync();
        return Ok(data);
    }

    // ✅ GET /api/reportes/mi-historial
    [HttpGet("mi-historial")]
    public async Task<IActionResult> MiHistorial([FromQuery] string usuarioId)
    {
        var data = await _reportesService.HistorialUsuarioAsync(usuarioId);
        return Ok(data);
    }

    // ✅ GET /api/prestamos/vencidos
    [HttpGet("/api/prestamos/vencidos")]
    public async Task<IActionResult> PrestamosVencidos()
    {
        var data = await _reportesService.PrestamosVencidosAsync();
        return Ok(data);
    }
}