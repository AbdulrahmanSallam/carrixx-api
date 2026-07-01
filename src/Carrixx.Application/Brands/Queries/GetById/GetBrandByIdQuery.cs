using Carrixx.Domain.Brands;
using ErrorOr;
using MediatR;

namespace Carrixx.Application.Brands.Queries.GetById;

public sealed record GetBrandByIdQuery(Guid BrandId) : IRequest<ErrorOr<Brand>>;