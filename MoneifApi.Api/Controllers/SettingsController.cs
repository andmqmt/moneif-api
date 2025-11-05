using Microsoft.AspNetCore.Mvc;
using MoneifApi.Application.DTOs;
using MoneifApi.Application.Interfaces;
using MoneifApi.Api.Attributes;

namespace MoneifApi.Api.Controllers;

[ApiController]
[Route("api/v1/settings")]
[RequireInviteCode]
public class SettingsController : ControllerBase
{
    private readonly ISettingsService _settingsService;

    public SettingsController(ISettingsService settingsService)
    {
        _settingsService = settingsService;
    }

    /// <summary>
    /// Retorna configurações do usuário
    /// </summary>
    /// <returns>Configurações atuais</returns>
    [HttpGet]
    public async Task<ActionResult<SettingsDto>> GetSettings()
    {
        try
        {
            var userId = HttpContext.Items["UserId"]?.ToString();
            var result = await _settingsService.GetSettingsAsync(userId!);
            
            return Ok(result);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Erro interno do servidor" });
        }
    }

    /// <summary>
    /// Atualiza configurações do usuário
    /// </summary>
    /// <param name="request">Novas configurações</param>
    /// <returns>Configurações atualizadas</returns>
    [HttpPut]
    public async Task<ActionResult<SettingsDto>> UpdateSettings([FromBody] UpdateSettingsDto request)
    {
        try
        {
            var userId = HttpContext.Items["UserId"]?.ToString();
            var result = await _settingsService.UpdateSettingsAsync(userId!, request);
            
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return UnprocessableEntity(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Erro interno do servidor" });
        }
    }
}