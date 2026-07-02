using Carrixx.Domain.Common;
using Carrixx.Domain.Inquiries;
using Carrixx.Domain.Sales;
using Carrixx.Domain.Users.Events;
using ErrorOr;
using Microsoft.AspNetCore.Identity;
using Throw;

namespace Carrixx.Domain.Users;

public sealed class User : IdentityUser<Guid>
{
    public string FirstName { get; private set; } = null!;
    public string LastName { get; private set; } = null!;
    public UserRole Role { get; private set; } = null!;
    public bool IsActive { get; private set; }
    public DateTime? LastLoginAt { get; private set; }
    public string? RefreshToken { get; private set; }
    public DateTime? RefreshTokenExpiryTime { get; private set; }
    public string? ProfilePictureUrl { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    // Change from IDomainEvent to DomainEvent (the abstract class)
    private readonly List<DomainEvent> _domainEvents = new();
    public IReadOnlyCollection<DomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    private readonly List<Sale> _sales = new();
    public IReadOnlyCollection<Sale> Sales => _sales.AsReadOnly();

    private readonly List<Inquiry> _inquiries = new();
    public IReadOnlyCollection<Inquiry> Inquiries => _inquiries.AsReadOnly();

    private User()
    {
        CreatedAt = DateTime.UtcNow;
        IsActive = true;
    }

    private User(
        string firstName,
        string lastName,
        string email,
        string userName,
        UserRole role) : this()
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        UserName = userName;
        Role = role;
    }

    public static ErrorOr<User> Create(
        string firstName,
        string lastName,
        string email,
        UserRole role)
    {
        var errors = new List<Error>();

        if (string.IsNullOrWhiteSpace(firstName))
            errors.Add(Error.Validation("User.FirstName", "First name is required"));
        if (firstName is { Length: > 50 })
            errors.Add(Error.Validation("User.FirstName", "First name cannot exceed 50 characters"));

        if (string.IsNullOrWhiteSpace(lastName))
            errors.Add(Error.Validation("User.LastName", "Last name is required"));
        if (lastName is { Length: > 50 })
            errors.Add(Error.Validation("User.LastName", "Last name cannot exceed 50 characters"));

        if (string.IsNullOrWhiteSpace(email))
            errors.Add(Error.Validation("User.Email", "Email is required"));

        if (errors.Any())
            return errors;

        var user = new User(
            firstName.Trim(),
            lastName.Trim(),
            email.Trim().ToLowerInvariant(),
            email.Trim().ToLowerInvariant(),
            role);

        user.AddDomainEvent(new UserCreatedEvent(user.Id, user.Email!, user.FullName, role.Name));

        return user;
    }

    public static User CreateOrThrow(
        string firstName,
        string lastName,
        string email,
        UserRole role)
    {
        firstName.ThrowIfNull().IfWhiteSpace();
        lastName.ThrowIfNull().IfWhiteSpace();
        email.ThrowIfNull().IfWhiteSpace();
        firstName.Throw().IfLongerThan(50);
        lastName.Throw().IfLongerThan(50);

        var user = new User(
            firstName.Trim(),
            lastName.Trim(),
            email.Trim().ToLowerInvariant(),
            email.Trim().ToLowerInvariant(),
            role);

        user.AddDomainEvent(new UserCreatedEvent(user.Id, user.Email!, user.FullName, role.Name));

        return user;
    }

    public ErrorOr<Success> UpdateProfile(string firstName, string lastName)
    {
        if (string.IsNullOrWhiteSpace(firstName) && string.IsNullOrWhiteSpace(lastName))
            return Error.Validation("User.Profile", "At least one field must be provided");

        if (!string.IsNullOrWhiteSpace(firstName))
        {
            if (firstName.Length > 50)
                return Error.Validation("User.FirstName", "First name cannot exceed 50 characters");
            FirstName = firstName.Trim();
        }

        if (!string.IsNullOrWhiteSpace(lastName))
        {
            if (lastName.Length > 50)
                return Error.Validation("User.LastName", "Last name cannot exceed 50 characters");
            LastName = lastName.Trim();
        }

        UpdatedAt = DateTime.UtcNow;
        return Result.Success;
    }

    public ErrorOr<Success> UpdateRole(UserRole newRole)
    {
        if (Role == newRole)
            return Error.Validation("User.Role", "User already has this role");

        Role = newRole;
        UpdatedAt = DateTime.UtcNow;
        return Result.Success;
    }

    public void RecordLogin()
    {
        LastLoginAt = DateTime.UtcNow;
        AddDomainEvent(new UserLoggedInEvent(Id, Email!));
    }

    public ErrorOr<Success> SetRefreshToken(string refreshToken, DateTime expiryTime)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
            return Error.Validation("User.RefreshToken", "Refresh token cannot be empty");
        if (expiryTime <= DateTime.UtcNow)
            return Error.Validation("User.RefreshToken", "Expiry time must be in the future");

        RefreshToken = refreshToken;
        RefreshTokenExpiryTime = expiryTime;
        return Result.Success;
    }

    public void RevokeRefreshToken()
    {
        RefreshToken = null;
        RefreshTokenExpiryTime = null;
    }

    public ErrorOr<Success> Deactivate(Guid? deactivatedByUserId = null)
    {
        if (!IsActive)
            return Error.Conflict("User.AlreadyDeactivated", "User is already deactivated");

        IsActive = false;
        RevokeRefreshToken();
        UpdatedAt = DateTime.UtcNow;
        AddDomainEvent(new UserDeactivatedEvent(Id, Email!, deactivatedByUserId));
        return Result.Success;
    }

    public ErrorOr<Success> Activate()
    {
        if (IsActive)
            return Error.Conflict("User.AlreadyActive", "User is already active");

        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
        return Result.Success;
    }

    public void UpdateProfilePicture(string pictureUrl)
    {
        pictureUrl.ThrowIfNull().IfWhiteSpace();
        ProfilePictureUrl = pictureUrl.Trim();
        UpdatedAt = DateTime.UtcNow;
    }

    public string FullName => $"{FirstName} {LastName}";

    private void AddDomainEvent(DomainEvent domainEvent)
    {
        _domainEvents.Add(domainEvent);
    }

    public void RemoveDomainEvent(DomainEvent domainEvent)
    {
        _domainEvents.Remove(domainEvent);
    }

    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }
}