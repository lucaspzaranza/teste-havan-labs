using System.Net;
using System.Text.Json;
using Api.DTOs;

namespace Api.Services.ZipCodes;

public class ZipCodeService : IZipCodeService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<ZipCodeService> _logger;

    public ZipCodeService(
        HttpClient httpClient, ILogger<ZipCodeService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<ZipCodeLookupResult> LookupAsync(
    string zipCode, CancellationToken cancellationToken = default)
    {
        // Aqui eu deixo só dígitos, assim "60000-000" and "60000000" serão equivalentes.
        var digits = new string((zipCode ?? string.Empty).Where(char.IsDigit).ToArray());

        if (digits.Length != 8)
            return ZipCodeLookupResult.Failure(ZipCodeLookupStatus.InvalidFormat);

        try
        {
            using var response = await _httpClient.GetAsync(
                $"cep/v1/{digits}", cancellationToken);

            if (response.StatusCode == HttpStatusCode.NotFound)
                return ZipCodeLookupResult.Failure(ZipCodeLookupStatus.NotFound);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning(
                    "Serviço de CEP retornou status {StatusCode}", (int)response.StatusCode);
                return ZipCodeLookupResult.Failure(ZipCodeLookupStatus.ServiceUnavailable);
            }

            var body = await response.Content
                .ReadFromJsonAsync<BrasilApiResponseDTO>(cancellationToken);

            if (body is null)
                return ZipCodeLookupResult.Failure(ZipCodeLookupStatus.ServiceUnavailable);

            return ZipCodeLookupResult.Found(new ZipCodeAddress(
                body.ZipCode,
                body.Street ?? string.Empty,
                body.Neighborhood ?? string.Empty,
                body.City ?? string.Empty,
                body.State ?? string.Empty));
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Não foi possível acessar o serviço de CEP");
            return ZipCodeLookupResult.Failure(ZipCodeLookupStatus.ServiceUnavailable);
        }
        catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            _logger.LogError(ex, "Serviço de CEP expirou");
            return ZipCodeLookupResult.Failure(ZipCodeLookupStatus.ServiceUnavailable);
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Resposta inesperada do serviço de CEP");
            return ZipCodeLookupResult.Failure(ZipCodeLookupStatus.ServiceUnavailable);
        }
    }
}