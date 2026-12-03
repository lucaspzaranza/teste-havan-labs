namespace Api.Services.ZipCodes;

public record ZipCodeAddress(
    string ZipCode,
    string Street,
    string Neighborhood,
    string City,
    string State);

public enum ZipCodeLookupStatus
{
    Success,
    InvalidFormat,
    NotFound,
    ServiceUnavailable
}

public record ZipCodeLookupResult(ZipCodeLookupStatus Status, ZipCodeAddress? Address = null)
{
    public static ZipCodeLookupResult Found(ZipCodeAddress address) =>
        new(ZipCodeLookupStatus.Success, address);

    public static ZipCodeLookupResult Failure(ZipCodeLookupStatus status) =>
        new(status);
}