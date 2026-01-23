namespace SupportRag.Domain.Entities;

public enum TicketStatus { Open, WaitingPayment, Resolved }

public sealed class SupportTicket
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Subject { get; set; } = "";
    public string RequesterEmail { get; set; } = "";
    public string? WorkerId { get; set; }
    public string? WorkerName { get; set; }
    public string Channel { get; set; } = "chat";
    public TicketStatus Status { get; set; } = TicketStatus.Open;
    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
    public List<ChatTurn> Turns { get; } = [];
    public string? PaymentId { get; set; }
}

public sealed class ChatTurn
{
    public string Role { get; init; } = "user";
    public string Content { get; init; } = "";
    public DateTimeOffset At { get; init; } = DateTimeOffset.UtcNow;
    public IReadOnlyList<string> Citations { get; init; } = [];
}
