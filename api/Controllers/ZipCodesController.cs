using Api.Services.ZipCodes;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/zipcodes")]
public class ZipCodesController : ControllerBase
{
    private readonly IZipCodeService _zipCodeService;

    public ZipCodesController(IZipCodeService zipCodeService)
    {
        _zipCodeService = zipCodeService;
    }

    [HttpGet("{zipCode}")]
    [ProducesResponseType(typeof(ZipCodeAddress), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> GetByZipCode(
        string zipCode, CancellationToken cancellationToken)
    {
        var result = await _zipCodeService.LookupAsync(zipCode, cancellationToken);

        return result.Status switch
        {
            ZipCodeLookupStatus.Success => Ok(result.Address),

            ZipCodeLookupStatus.InvalidFormat => Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "CEP inválido",
                detail: "CEP inválido. Informe 8 dígitos."),

            ZipCodeLookupStatus.NotFound => Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "CEP não encontrado",
                detail: "CEP não encontrado."),

            _ => Problem(
                statusCode: StatusCodes.Status503ServiceUnavailable,
                title: "Zip code service unavailable",
                detail: "Não foi possível consultar o CEP agora. Tente novamente em instantes.")
        };
    }
}