using Ardalis.SmartEnum;

namespace Carrixx.Domain.Inquiries;

public sealed class InquiryStatus : SmartEnum<InquiryStatus>
{
    public static readonly InquiryStatus New = new("New", 1, "New inquiry");
    public static readonly InquiryStatus InProgress = new("In Progress", 2, "Being handled");
    public static readonly InquiryStatus Responded = new("Responded", 3, "Response sent");
    public static readonly InquiryStatus Closed = new("Closed", 4, "Inquiry resolved");
    public static readonly InquiryStatus Spam = new("Spam", 5, "Marked as spam");
    public static readonly InquiryStatus FollowUp = new("Follow Up", 6, "Requires follow-up");

    public string Description { get; }

    private InquiryStatus(string name, int value, string description) : base(name, value)
    {
        Description = description;
    }

    public bool IsActive() => this == New || this == InProgress || this == FollowUp;
}