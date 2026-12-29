
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using ApiGames.DTOs;
using ApiGames.Models;

namespace Services;

public class CheapSharkService
{
    private readonly HttpClient _httpClient;

    public CheapSharkService(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("ApiGames/1.0");
    }

    public async Task<DealsPageViewModel> GetDealsAsync(
        int pageNumber,
        string? searchTerm = null,
        CancellationToken cancellationToken = default)
    {
        pageNumber = Math.Max(0, pageNumber);
        var query = $"pageNumber={pageNumber}&pageSize=20";
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query += $"&title={Uri.EscapeDataString(searchTerm.Trim())}";
        }

        using var response = await _httpClient.GetAsync(
            $"https://www.cheapshark.com/api/1.0/deals?{query}",
            cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);
            throw new HttpRequestException(
                $"CheapShark retornou {(int)response.StatusCode} ({response.ReasonPhrase}). " +
                $"Resposta: {responseBody}",
                null,
                response.StatusCode);
        }

        var deals = await response.Content.ReadFromJsonAsync<List<GameDto>>(
            cancellationToken: cancellationToken);

        if (deals is null)
        {
            throw new JsonException("The CheapShark API returned an empty response.");
        }

        var totalPages = response.Headers.TryGetValues("X-Total-Page-Count", out var pageCountValues)
            && int.TryParse(pageCountValues.FirstOrDefault(), out var pageCount)
                ? pageCount
                : (deals.Count > 0 ? pageNumber + 1 : 0);

        return new DealsPageViewModel
        {
            Deals = deals,
            PageNumber = pageNumber,
            TotalPages = totalPages,
            SearchTerm = searchTerm?.Trim()
        };
    }
}
