using Microsoft.AspNetCore.Mvc;
using MoneifApi.Application.DTOs;
using MoneifApi.Application.Interfaces;
using MoneifApi.Api.Attributes;

namespace MoneifApi.Api.Controllers;

[ApiController]
[Route("api/v1/transactions")]
[RequireInviteCode]
public class TransactionsController : ControllerBase
{
    private readonly ITransactionService _transactionService;

    public TransactionsController(ITransactionService transactionService)
    {
        _transactionService = transactionService;
    }

    /// <summary>
    /// Lista transações do usuário com paginação
    /// </summary>
    /// <param name="page">Página (padrão: 1)</param>
    /// <param name="pageSize">Tamanho da página (padrão: 50, máximo: 1000)</param>
    /// <returns>Lista paginada de transações</returns>
    [HttpGet]
    public async Task<ActionResult<PaginatedResult<TransactionDto>>> GetTransactions(
        [FromQuery] int page = 1, 
        [FromQuery] int pageSize = 50)
    {
        try
        {
            var userId = HttpContext.Items["UserId"]?.ToString();
            var result = await _transactionService.GetTransactionsAsync(userId!, page, pageSize);
            
            return Ok(result);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Erro interno do servidor" });
        }
    }

    /// <summary>
    /// Cria nova transação
    /// </summary>
    /// <param name="request">Dados da transação</param>
    /// <returns>Transação criada</returns>
    [HttpPost]
    public async Task<ActionResult<TransactionDto>> CreateTransaction([FromBody] CreateTransactionDto request)
    {
        try
        {
            var userId = HttpContext.Items["UserId"]?.ToString();
            var result = await _transactionService.CreateTransactionAsync(request, userId!);
            
            return CreatedAtAction(nameof(GetTransactions), new { }, result);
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

    /// <summary>
    /// Atualiza uma transação
    /// </summary>
    /// <param name="id">ID da transação</param>
    /// <param name="request">Dados da transação</param>
    /// <returns>Transação atualizada</returns>
    [HttpPut("{id}")]
    public async Task<ActionResult<TransactionDto>> UpdateTransaction(string id, [FromBody] UpdateTransactionDto request)
    {
        try
        {
            var userId = HttpContext.Items["UserId"]?.ToString();
            var result = await _transactionService.UpdateTransactionAsync(id, request, userId!);
            
            if (result == null)
                return NotFound();
                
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

    /// <summary>
    /// Remove transação
    /// </summary>
    /// <param name="id">ID da transação</param>
    /// <returns>No Content</returns>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTransaction(string id)
    {
        try
        {
            var userId = HttpContext.Items["UserId"]?.ToString();
            var result = await _transactionService.DeleteTransactionAsync(id, userId!);
            
            if (result)
                return NoContent();
            else
                return NotFound();
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Erro interno do servidor" });
        }
    }
}