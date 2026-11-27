using BuildingBlocks.Core.Domain.Shared;
using MediatR;
using ProductCatalog.Domain.Entities;
using ProductCatalog.Domain.Errors;
using ProductCatalog.Domain.Repositories;

namespace ProductCatalog.Application.Queries;

public sealed class GetBrandsQueryHandler
    : IRequestHandler<GetBrandsQuery, Result<List<BrandDto>>>,
      IRequestHandler<GetBrandByIdQuery, Result<BrandDto>>
{
    private readonly IBrandRepository _brandRepository;

    public GetBrandsQueryHandler(IBrandRepository brandRepository)
    {
        _brandRepository = brandRepository;
    }

    public async Task<Result<List<BrandDto>>> Handle(
        GetBrandsQuery request,
        CancellationToken cancellationToken)
    {
        var brands = await _brandRepository.FindAsync(cancellationToken: cancellationToken);
        var results = brands
            .OrderBy(brand => brand.Name)
            .Select(ToDto)
            .ToList();

        return Result<List<BrandDto>>.Success(results);
    }

    public async Task<Result<BrandDto>> Handle(
        GetBrandByIdQuery request,
        CancellationToken cancellationToken)
    {
        var brand = await _brandRepository.FindById(request.Id, cancellationToken);
        return brand is null
            ? Result<BrandDto>.Failure(BrandErrors.NotFound)
            : Result<BrandDto>.Success(ToDto(brand));
    }

    private static BrandDto ToDto(Brand brand) =>
        new(brand.Id, brand.Name, brand.Description);
}
