using ApiGames.DTOs;

namespace ApiGames.Models;

public class DealsPageViewModel
{
    public IReadOnlyList<GameDto> Deals { get; init; } = [];
    public int PageNumber { get; init; }
    public int TotalPages { get; init; }
    public string? SearchTerm { get; init; }
}
