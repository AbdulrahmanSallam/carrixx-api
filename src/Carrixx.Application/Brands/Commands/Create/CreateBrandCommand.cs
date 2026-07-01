using Carrixx.Domain.Brands;
using ErrorOr;
using MediatR;

namespace Carrixx.Application.Brands.Commands.Create;

public sealed record CreateBrandCommand(
    string Name,
    string? LogoUrl,
    string? CountryOfOrigin,
    string? Description) : IRequest<ErrorOr<Brand>>;