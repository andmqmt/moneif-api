using Microsoft.AspNetCore.Mvc;
using MoneifApi.Application.DTOs;
using MoneifApi.Application.Interfaces;

namespace MoneifApi.Api.Controllers;

[ApiController]
[Route("api/v1/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>
    /// Valida código de convite
    /// </summary>
    /// <param name="request">Dados do código de convite</param>
    /// <returns>Resultado da validação</returns>
    [HttpPost("validate")]
    public async Task<ActionResult<ValidateInviteCodeResponse>> ValidateInviteCode([FromBody] ValidateInviteCodeRequest request)
    {
        try
        {
            var result = await _authService.ValidateInviteCodeAsync(request.Code);
            
            if (!result.Valid)
            {
                return Unauthorized(result);
            }

            return Ok(result);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Erro interno do servidor" });
        }
    }
}