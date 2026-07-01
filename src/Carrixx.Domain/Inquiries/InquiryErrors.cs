using ErrorOr;

namespace Carrixx.Domain.Inquiries;

public static class InquiryErrors
{
    public static readonly Error NotFound = Error.NotFound(
        code: "Inquiry.NotFound",
        description: "Inquiry not found");

    public static readonly Error InvalidMessage = Error.Validation(
        code: "Inquiry.InvalidMessage",
        description: "Message cannot be empty");

    public static readonly Error MessageTooLong = Error.Validation(
        code: "Inquiry.MessageTooLong",
        description: "Message cannot exceed 2000 characters");
}