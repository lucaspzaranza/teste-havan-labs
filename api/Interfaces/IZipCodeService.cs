namespace Api.Services.ZipCodes;

public interface IZipCodeService
{
    Task<ZipCodeLookupResult> LookupAsync(
        string zipCode, CancellationToken cancellationToken = default);
}