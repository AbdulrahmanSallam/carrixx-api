using Carrixx.Domain.Features;
using ErrorOr;
using MediatR;

namespace Carrixx.Application.Features.Queries.GetAll;

public sealed record GetAllFeaturesQuery : IRequest<ErrorOr<List<Feature>>>;