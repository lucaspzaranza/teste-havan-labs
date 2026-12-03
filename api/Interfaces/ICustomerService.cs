using Api.DTOs;

namespace Api.Interfaces;

public interface ICustomerService
{
    Task<CustomerResponseDTO> CreateAsync(
        CreateCustomerRequestDTO request, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CustomerResponseDTO>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<CustomerResponseDTO?> GetByIdAsync(
        int id, CancellationToken cancellationToken = default);
}