using MoneifApi.Application.DTOs;

namespace MoneifApi.Application.Interfaces;

public interface IBalanceService
{
    Task<BalanceDto> GetBalanceAsync(string userId);
}