namespace Api.DTOs;

public record CustomerResponseDTO
(
    int Id,
    string Name,
    string Phone,
    string ZipCode,
    string Street,
    string Neighborhood,
    string City,
    string State,
    string Number,
    string? Complement,
    DateTime CreatedAt
);