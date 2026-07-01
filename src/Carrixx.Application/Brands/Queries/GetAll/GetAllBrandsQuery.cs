using Carrixx.Domain.Brands;
using ErrorOr;
using MediatR;

namespace Carrixx.Application.Brands.Queries.GetAll;

public sealed record GetAllBrandsQuery : IRequest<ErrorOr<List<Brand>>>;


