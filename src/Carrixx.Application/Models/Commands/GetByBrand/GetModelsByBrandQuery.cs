using Carrixx.Domain.Models;
using ErrorOr;
using MediatR;

namespace Carrixx.Application.Models.Queries.GetByBrand;

public sealed record GetModelsByBrandQuery(Guid BrandId) : IRequest<ErrorOr<List<Model>>>;