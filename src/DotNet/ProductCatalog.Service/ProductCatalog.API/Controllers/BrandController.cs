using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductCatalog.API.Contracts;
using ProductCatalog.Application.Commands;
using ProductCatalog.Application.Queries;

namespace ProductCatalog.API.Controllers;

[ApiController]
[Route("api/brands")]
[Produces("application/json")]
public sealed class BrandController : ApiController
{
    public BrandController(ISender sender) : base(sender)
    {
    }

    /// <summary>Gets all brands available in the catalog.</summary>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(List<BrandDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetBrandsQuery(), cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : HandleFailure(result);
    }

    /// <summary>Gets a brand by its identifier.</summary>
    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(BrandDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetBrandByIdQuery(id), cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : HandleFailure(result);
    }

    /// <summary>Creates a brand.</summary>
    [HttpPost]
    [Authorize(Policy = "catalog-write")]
    [ProducesResponseType(typeof(BrandDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(
        CreateBrandRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new CreateBrandCommand(request.Name, request.Description),
            cancellationToken);

        if (!result.IsSuccess)
        {
            return HandleFailure(result);
        }

        var response = new BrandDto(result.Value, request.Name.Trim(), request.Description?.Trim());
        return CreatedAtAction(nameof(GetById), new { id = result.Value }, response);
    }
}
