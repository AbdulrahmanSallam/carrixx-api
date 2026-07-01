using Carrixx.Domain.Brands;
using ErrorOr;
using MediatR;

namespace Carrixx.Application.Brands.Commands.ToggleStatus;

public sealed record ToggleBrandStatusCommand(Guid BrandId) : IRequest<ErrorOr<Brand>>;
