using Carrixx.Domain.Models;
using ErrorOr;
using MediatR;

namespace Carrixx.Application.Models.Commands.Create;

public sealed record CreateModelCommand(
    string Name,
    int Year,
    Guid BrandId,
    string? BodyType) : IRequest<ErrorOr<Model>>;