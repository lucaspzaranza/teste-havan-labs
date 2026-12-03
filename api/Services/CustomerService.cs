using Api.Data;
using Api.DTOs;
using Api.Entities;
using Api.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Api.Services;

public class CustomerService : ICustomerService
{
    private readonly AppDbContext _context;

    public CustomerService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CustomerResponseDTO> CreateAsync(
    CreateCustomerRequestDTO request, CancellationToken cancellationToken = default)
    {
        var customer = new Customer
        {
            Name = request.Name.Trim(),
            Phone = OnlyDigits(request.Phone),
            ZipCode = OnlyDigits(request.ZipCode),
            Street = request.Street.Trim(),
            Neighborhood = request.Neighborhood.Trim(),
            City = request.City.Trim(),
            State = request.State.Trim().ToUpperInvariant(),
            Number = request.Number.Trim(),
            Complement = string.IsNullOrWhiteSpace(request.Complement)
                ? null
                : request.Complement.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        _context.Customers.Add(customer);
        await _context.SaveChangesAsync(cancellationToken);

        return ToResponse(customer);
    }

    public async Task<IReadOnlyList<CustomerResponseDTO>> GetAllAsync(
    CancellationToken cancellationToken = default)
    {
        var customers = await _context.Customers
            .AsNoTracking()
            .OrderByDescending(c => c.Id)
            .ToListAsync(cancellationToken);

        return customers.Select(ToResponse).ToList();
    }

    public async Task<CustomerResponseDTO?> GetByIdAsync(
    int id, CancellationToken cancellationToken = default)
    {
        var customer = await _context.Customers
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

        return customer is null ? null : ToResponse(customer);
    }

    private static string OnlyDigits(string value) =>
        new(value.Where(char.IsDigit).ToArray());

    private static CustomerResponseDTO ToResponse(Customer customer) =>
        new(customer.Id,
            customer.Name,
            customer.Phone,
            customer.ZipCode,
            customer.Street,
            customer.Neighborhood,
            customer.City,
            customer.State,
            customer.Number,
            customer.Complement,
            customer.CreatedAt);
}