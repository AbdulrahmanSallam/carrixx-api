using System.Text.RegularExpressions;
using ErrorOr;
using Throw;

namespace Carrixx.Domain.Common.ValueObjects;

public sealed class ContactInfo : IEquatable<ContactInfo>
{
    public string Email { get; }
    public string PhoneNumber { get; }
    public string? AlternatePhoneNumber { get; }

    private ContactInfo(string email, string phoneNumber, string? alternatePhoneNumber)
    {
        Email = email;
        PhoneNumber = phoneNumber;
        AlternatePhoneNumber = alternatePhoneNumber;
    }

    public static ErrorOr<ContactInfo> Create(string email, string phoneNumber, string? alternatePhoneNumber = null)
    {
        var errors = new List<Error>();

        if (string.IsNullOrWhiteSpace(email))
            errors.Add(Error.Validation("ContactInfo.Email", "Email is required"));
        else if (!IsValidEmail(email))
            errors.Add(Error.Validation("ContactInfo.Email", "Invalid email format"));

        if (string.IsNullOrWhiteSpace(phoneNumber))
            errors.Add(Error.Validation("ContactInfo.PhoneNumber", "Phone number is required"));
        else if (!IsValidPhoneNumber(phoneNumber))
            errors.Add(Error.Validation("ContactInfo.PhoneNumber", "Invalid phone number format"));

        if (!string.IsNullOrWhiteSpace(alternatePhoneNumber) && !IsValidPhoneNumber(alternatePhoneNumber))
            errors.Add(Error.Validation("ContactInfo.AlternatePhoneNumber", "Invalid alternate phone number format"));

        if (errors.Any())
            return errors;

        return new ContactInfo(email.Trim().ToLowerInvariant(), phoneNumber.Trim(), alternatePhoneNumber?.Trim());
    }

    public static ContactInfo CreateOrThrow(string email, string phoneNumber, string? alternatePhoneNumber = null)
    {
        email.ThrowIfNull().IfWhiteSpace();
        phoneNumber.ThrowIfNull().IfWhiteSpace();

        if (!IsValidEmail(email))
            throw new ArgumentException("Invalid email format");

        if (!IsValidPhoneNumber(phoneNumber))
            throw new ArgumentException("Invalid phone number format");

        if (!string.IsNullOrWhiteSpace(alternatePhoneNumber) && !IsValidPhoneNumber(alternatePhoneNumber))
            throw new ArgumentException("Invalid alternate phone number format");

        return new ContactInfo(email.Trim().ToLowerInvariant(), phoneNumber.Trim(), alternatePhoneNumber?.Trim());
    }

    private static bool IsValidEmail(string email)
    {
        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }

    private static bool IsValidPhoneNumber(string phoneNumber)
    {
        return Regex.IsMatch(phoneNumber, @"^\+?[\d\s\-\(\)]{7,15}$");
    }

    public bool Equals(ContactInfo? other)
    {
        if (other is null) return false;
        return Email == other.Email &&
               PhoneNumber == other.PhoneNumber &&
               AlternatePhoneNumber == other.AlternatePhoneNumber;
    }

    public override bool Equals(object? obj) => obj is ContactInfo other && Equals(other);
    public override int GetHashCode() => HashCode.Combine(Email, PhoneNumber, AlternatePhoneNumber);
}