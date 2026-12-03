using System.Text.Json;
using System.Text.Json.Serialization;

namespace Api.DTOs;

// Formato da resposta do ViaCEP (contrato do provedor externo)
internal sealed record ViaCepResponseDTO(
    [property: JsonPropertyName("logradouro")] string? Street,
    [property: JsonPropertyName("bairro")] string? Neighborhood,
    [property: JsonPropertyName("localidade")] string? City,
    [property: JsonPropertyName("uf")] string? State,
    [property: JsonPropertyName("erro")] JsonElement? Error)
{
    // O ViaCEP responde 200 com {"erro": true} quando o CEP não existe
    public bool IsNotFound =>
        Error is { } error &&
        (error.ValueKind == JsonValueKind.True ||
         (error.ValueKind == JsonValueKind.String && error.GetString() == "true"));
}