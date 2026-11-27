using BuildingBlocks.Core.Domain.Shared;
using MediatR;
using ProductCatalog.Domain.Entities;
using ProductCatalog.Domain.Errors;
using ProductCatalog.Domain.Repositories;

namespace ProductCatalog.Application.Commands;

public sealed class CreateBrandCommandHandler : IRequestHandler<CreateBrandCommand, Result<Guid>>
{
    private readonly IBrandRepository _brandRepository;

    public CreateBrandCommandHandler(IBrandRepository brandRepository)
    {
        _brandRepository = brandRepository;
    }

    public async Task<Result<Guid>> Handle(
        CreateBrandCommand request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return Result<Guid>.Failure(BrandErrors.NameRequired);
        }

        var name = request.Name.Trim();
        if (name.Length > 120)
        {
            return Result<Guid>.Failure(BrandErrors.NameTooLong);
        }

        if (await _brandRepository.AnyAsync(
                brand => brand.Name.ToLower() == name.ToLower(),
                cancellationToken))
        {
            return Result<Guid>.Failure(BrandErrors.NameAlreadyExists);
        }

        var brand = Brand.Create(name, request.Description?.Trim());
        await _brandRepository.AddAsync(brand, cancellationToken: cancellationToken);

        return Result<Guid>.Success(brand.Id);
    }
}
