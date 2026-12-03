using System.Text.Json.Serialization;

namespace Api.Dtos;

internal record BrasilApiResponse
(
    [property: JsonPropertyName("cep")] string ZipCode,
    [property: JsonPropertyName("street")] string? Street,
    [property: JsonPropertyName("neighborhood")] string? Neighborhood,
    [property: JsonPropertyName("city")] string? City,
    [property: JsonPropertyName("state")] string? State
);