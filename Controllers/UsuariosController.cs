using Microsoft.AspNetCore.Mvc;
using Examen_Parcial.Services;
using Examen_Parcial.Dtos;

namespace Examen_Parcial.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsuariosController : ControllerBase
{
    private readonly UsuariosService _usuarioService;

    public UsuariosController(UsuariosService usuarioService)
    {
        _usuarioService = usuarioService;
    }

    // ✅ PUT /api/usuarios/{id}/cambiar-rol
    [HttpPut("{id}/cambiar-rol")]
    public async Task<IActionResult> CambiarRol(string id, [FromBody] CambiarRolDto dto)
    {
        try
        {
            await _usuarioService.CambiarRolAsync(dto.AdminId, id, dto.NuevoRol);
            return Ok(new { mensaje = "Rol actualizado correctamente" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // ✅ PUT /api/usuarios/{id}/gestionar-multa
    [HttpPut("{id}/gestionar-multa")]
    public async Task<IActionResult> GestionarMulta(string id, [FromBody] GestionMultaDto dto)
    {
        try
        {
            await _usuarioService.GestionarMultaAsync(id, dto.Monto);
            return Ok(new { mensaje = "Multa actualizada correctamente" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // ✅ PUT /api/usuarios/{id}/toggle-estado
    [HttpPut("{id}/toggle-estado")]
    public async Task<IActionResult> ToggleEstado(string id)
    {
        try
        {
            await _usuarioService.ToggleEstadoAsync(id);
            return Ok(new { mensaje = "Estado de usuario actualizado correctamente" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // ✅ GET /api/estadisticas
    [HttpGet("/api/estadisticas")]
    public async Task<IActionResult> ObtenerEstadisticas()
    {
        var stats = await _usuarioService.ObtenerEstadisticasAsync();
        return Ok(stats);
    }
}
