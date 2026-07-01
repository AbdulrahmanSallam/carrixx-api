using Carrixx.Domain.Common;
using Carrixx.Domain.Common.Events;
using Carrixx.Domain.Common.ValueObjects;
using Carrixx.Domain.Enums;
using Carrixx.Domain.Inquiries.Events;
using Carrixx.Domain.Users;
using Carrixx.Domain.Vehicles;
using ErrorOr;
using Throw;

namespace Carrixx.Domain.Inquiries;

public sealed class Inquiry : Entity
{
    public Guid? VehicleId { get; private set; }
    public Guid? CustomerId { get; private set; }
    public string CustomerName { get; private set; }
    public ContactInfo ContactInfo { get; private set; }
    public string Message { get; private set; }
    public InquiryStatus Status { get; private set; }
    public string? Response { get; private set; }
    public DateTime? RespondedAt { get; private set; }

    public Vehicle? Vehicle { get; private set; }
    public User? Customer { get; private set; }

    private Inquiry() { }

    private Inquiry(
        Guid? vehicleId,
        Guid? customerId,
        string customerName,
        ContactInfo contactInfo,
        string message)
    {
        VehicleId = vehicleId;
        CustomerId = customerId;
        CustomerName = customerName;
        ContactInfo = contactInfo;
        Message = message;
        Status = InquiryStatus.New;
    }

    public static ErrorOr<Inquiry> Create(
        Guid? vehicleId,
        Guid? customerId,
        string customerName,
        ContactInfo contactInfo,
        string message)
    {
        var errors = new List<Error>();

        if (string.IsNullOrWhiteSpace(customerName))
            errors.Add(Error.Validation("Inquiry.CustomerName", "Customer name is required"));
        if (customerName?.Length > 100)
            errors.Add(Error.Validation("Inquiry.CustomerName", "Customer name cannot exceed 100 characters"));
        if (string.IsNullOrWhiteSpace(message))
            errors.Add(Error.Validation("Inquiry.Message", "Message is required"));
        if (message?.Length > 2000)
            errors.Add(Error.Validation("Inquiry.Message", "Message cannot exceed 2000 characters"));

        if (errors.Any())
            return errors;

        var inquiry = new Inquiry(vehicleId, customerId, customerName.Trim(), contactInfo, message.Trim());
        inquiry.AddDomainEvent(new InquiryCreatedEvent(inquiry.Id, vehicleId, customerName, contactInfo.Email));
        return inquiry;
    }

    public static Inquiry CreateOrThrow(
        Guid? vehicleId,
        Guid? customerId,
        string customerName,
        ContactInfo contactInfo,
        string message)
    {
        customerName.ThrowIfNull().IfWhiteSpace();
        customerName.Throw().IfCountGreaterThan(100);
        message.ThrowIfNull().IfWhiteSpace();
        message.Throw().IfCountGreaterThan(2000);

        var inquiry = new Inquiry(vehicleId, customerId, customerName.Trim(), contactInfo, message.Trim());
        inquiry.AddDomainEvent(new InquiryCreatedEvent(inquiry.Id, vehicleId, customerName, contactInfo.Email));
        return inquiry;
    }

    public ErrorOr<Success> UpdateStatus(InquiryStatus newStatus)
    {
        if (Status == InquiryStatus.Closed)
            return Error.Conflict("Inquiry.AlreadyClosed", "Cannot change status of closed inquiry");

        Status = newStatus;
        UpdateTimestamp();
        return Result.Success;
    }

    public ErrorOr<Success> AddResponse(string response)
    {
        if (string.IsNullOrWhiteSpace(response))
            return Error.Validation("Inquiry.Response", "Response cannot be empty");
        if (response.Length > 2000)
            return Error.Validation("Inquiry.Response", "Response cannot exceed 2000 characters");

        Response = response.Trim();
        RespondedAt = DateTime.UtcNow;
        Status = InquiryStatus.Responded;
        UpdateTimestamp();
        return Result.Success;
    }

    public ErrorOr<Success> Close()
    {
        if (Status == InquiryStatus.Closed)
            return Error.Conflict("Inquiry.AlreadyClosed", "Inquiry is already closed");

        Status = InquiryStatus.Closed;
        UpdateTimestamp();
        return Result.Success;
    }

    public ErrorOr<Success> MarkAsSpam()
    {
        Status = InquiryStatus.Spam;
        UpdateTimestamp();
        return Result.Success;
    }
}