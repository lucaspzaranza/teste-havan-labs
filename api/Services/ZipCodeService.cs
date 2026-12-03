using System.Net;
using System.Text.Json;
using Api.DTOs;
using Api.Interfaces;

namespace Api.Services.ZipCodes;

// Consulta endereços através do ViaCEP (https://viacep.com.br)
public class ZipCodeService : IZipCodeService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<ZipCodeService> _logger;

    public ZipCodeService(HttpClient httpClient, ILogger<ZipCodeService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<ZipCodeLookupResult> LookupAsync(
        string zipCode, CancellationToken cancellationToken = default)
    {
        // Mantém só os dígitos: "60440-131" e "60440131" são equivalentes
        var digits = new string((zipCode ?? string.Empty).Where(char.IsDigit).ToArray());

        if (digits.Length != 8)
            return ZipCodeLookupResult.Failure(ZipCodeLookupStatus.InvalidFormat);

        try
        {
            using var response = await _httpClient.GetAsync(
                $"{digits}/json/", cancellationToken);

            // O ViaCEP responde 400 para CEP com formato inválido
            if (response.StatusCode == HttpStatusCode.BadRequest)
                return ZipCodeLookupResult.Failure(ZipCodeLookupStatus.InvalidFormat);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning(
                    "Zip code service returned status {StatusCode}", (int)response.StatusCode);
                return ZipCodeLookupResult.Failure(ZipCodeLookupStatus.ServiceUnavailable);
            }

            var body = await response.Content
                .ReadFromJsonAsync<ViaCepResponseDTO>(cancellationToken);

            if (body is null)
                return ZipCodeLookupResult.Failure(ZipCodeLookupStatus.ServiceUnavailable);

            // CEP com formato válido, mas inexistente: o ViaCEP responde 200 com "erro"
            if (body.IsNotFound)
                return ZipCodeLookupResult.Failure(ZipCodeLookupStatus.NotFound);

            return ZipCodeLookupResult.Found(new ZipCodeAddress(
                digits,
                body.Street ?? string.Empty,
                body.Neighborhood ?? string.Empty,
                body.City ?? string.Empty,
                body.State ?? string.Empty));
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to reach the zip code service");
            return ZipCodeLookupResult.Failure(ZipCodeLookupStatus.ServiceUnavailable);
        }
        catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            // Não foi cancelado por quem chamou: o timeout do HttpClient estourou
            _logger.LogError(ex, "Zip code service timed out");
            return ZipCodeLookupResult.Failure(ZipCodeLookupStatus.ServiceUnavailable);
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Unexpected response from the zip code service");
            return ZipCodeLookupResult.Failure(ZipCodeLookupStatus.ServiceUnavailable);
        }
    }
}