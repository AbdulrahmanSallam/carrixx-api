using Carrixx.Domain.Brands;
using ErrorOr;
using MediatR;

namespace Carrixx.Application.Brands.Commands.Update;

public sealed record UpdateBrandCommand(
    Guid BrandId,
    string Name,
    string? LogoUrl,
    string? CountryOfOrigin,
    string? Description) : IRequest<ErrorOr<Brand>>;
