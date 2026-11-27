using BuildingBlocks.Core.CQRS;
using BuildingBlocks.Core.Domain.Shared;
using MediatR;
using ProductCatalog.Domain.Entities;
using ProductCatalog.Domain.Errors;
using ProductCatalog.Domain.Repositories;

namespace ProductCatalog.Application.Commands;

public class CreateProductCommandHandler :
    IRequestHandler<CreateProductCommand, Result<Guid>>,
    IRequestHandler<CreateProductCommandTx, Result<Guid>>
{
    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IBrandRepository _brandRepository;

    public CreateProductCommandHandler(
        IProductRepository productRepository,
        ICategoryRepository categoryRepository,
        IBrandRepository brandRepository)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
        _brandRepository = brandRepository;
    }

    public Task<Result<Guid>> Handle(CreateProductCommandTx request, CancellationToken cancellationToken) =>
        Handle((CreateProductCommand)request, cancellationToken);

    public async Task<Result<Guid>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return Result<Guid>.Failure(ProductErrors.NameRequired);
        }

        if (string.IsNullOrWhiteSpace(request.Slug))
        {
            return Result<Guid>.Failure(ProductErrors.SlugRequired);
        }

        var categoryIds = request.CategoryIds.Distinct().ToArray();
        if (categoryIds.Length == 0)
        {
            return Result<Guid>.Failure(ProductErrors.CategoryRequired);
        }

        if (!await _categoryRepository.AllExistAsync(categoryIds, cancellationToken))
        {
            return Result<Guid>.Failure(ProductErrors.CategoryNotFound);
        }

        if (request.BrandId.HasValue &&
            !await _brandRepository.AnyAsync(brand => brand.Id == request.BrandId.Value, cancellationToken))
        {
            return Result<Guid>.Failure(ProductErrors.BrandNotFound);
        }

        if (await _productRepository.SlugExistsAsync(request.Slug, cancellationToken))
        {
            return Result<Guid>.Failure(ProductErrors.SlugAlreadyExists);
        }

        var product = Product.Create(
            request.Name,
            request.Slug,
            categoryIds,
            request.Description,
            request.BrandId
        );

        await _productRepository.AddAsync(product, cancellationToken: cancellationToken);

        return Result<Guid>.Success(product.Id);
    }
}

public record CreateProductCommandTx(
    string Name,
    string Slug,
    IReadOnlyList<Guid> CategoryIds,
    string? Description = null,
    Guid? BrandId = null
) : CreateProductCommand(Name, Slug, CategoryIds, Description, BrandId), ITxRequest;
