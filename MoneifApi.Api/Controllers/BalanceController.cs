using Microsoft.AspNetCore.Mvc;
using MoneifApi.Application.DTOs;
using MoneifApi.Application.Interfaces;
using MoneifApi.Api.Attributes;

namespace MoneifApi.Api.Controllers;

[ApiController]
[Route("api/v1/balance")]
[RequireInviteCode]
public class BalanceController : ControllerBase
{
    private readonly IBalanceService _balanceService;

    public BalanceController(IBalanceService balanceService)
    {
        _balanceService = balanceService;
    }

    /// <summary>
    /// Retorna saldo atual do usuário
    /// </summary>
    /// <returns>Saldo consolidado com receitas, despesas e saldo atual</returns>
    [HttpGet]
    public async Task<ActionResult<BalanceDto>> GetBalance()
    {
        try
        {
            var userId = HttpContext.Items["UserId"]?.ToString();
            var result = await _balanceService.GetBalanceAsync(userId!);
            
            return Ok(result);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Erro interno do servidor" });
        }
    }
}