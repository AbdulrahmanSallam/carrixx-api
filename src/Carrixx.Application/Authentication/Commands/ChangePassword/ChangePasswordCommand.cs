using ErrorOr;
using MediatR;


namespace Carrixx.Application.Authentication.Commands.ChangePassword;

public sealed record ChangePasswordCommand(
    string CurrentPassword,
    string NewPassword,
    string ConfirmNewPassword) : IRequest<ErrorOr<Success>>;
