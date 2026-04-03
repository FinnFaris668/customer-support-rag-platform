using SupportRag.Application.Abstractions;
using SupportRag.Domain.Entities;

namespace SupportRag.Infrastructure.Support;

public sealed class SupportAgentService
{
    private readonly IAzureAiClient _ai;
    private readonly IWorkdayClient _workday;
    private readonly IPaymentGateway _payments;
    private readonly InMemoryTicketStore _store;

    public SupportAgentService(IAzureAiClient ai, IWorkdayClient workday, IPaymentGateway payments, InMemoryTicketStore store)
    {
        _ai = ai; _workday = workday; _payments = payments; _store = store;
    }

    public async Task<SupportTicket> StartAsync(string subject, string requesterEmail, CancellationToken ct = default)
    {
        var worker = await _workday.FindWorkerByEmailAsync(requesterEmail, ct);
        var ticket = new SupportTicket
        {
            Subject = subject.Trim(),
            RequesterEmail = requesterEmail.Trim(),
            WorkerId = worker?.WorkerId,
            WorkerName = worker?.FullName
        };
        ticket.Turns.Add(new ChatTurn { Role = "system", Content = worker is null
            ? "No Workday worker matched this email; continuing as guest requester."
            : $"Linked Workday worker {worker.FullName} ({worker.Title}, {worker.Department})." });
        return _store.Add(ticket);
    }

    public async Task<SupportTicket> AskAsync(Guid ticketId, string message, CancellationToken ct = default)
    {
        var ticket = _store.Get(ticketId) ?? throw new InvalidOperationException("Ticket not found.");
        ticket.Turns.Add(new ChatTurn { Role = "user", Content = message });
        var completion = await _ai.CompleteAsync(
            "You are an enterprise customer-support assistant with Workday and KB access.",
            $"Requester: {ticket.RequesterEmail} ({ticket.WorkerName ?? "unknown"}). Subject: {ticket.Subject}. Question: {message}",
            ct);
        ticket.Turns.Add(new ChatTurn { Role = "assistant", Content = completion.Text, Citations = completion.Citations });
        _store.Update(ticket);
        return ticket;
    }

    public async Task<object> EscalateWithFeeAsync(Guid ticketId, CancellationToken ct = default)
    {
        var ticket = _store.Get(ticketId) ?? throw new InvalidOperationException("Ticket not found.");
        var intent = await _payments.CreatePaymentIntentAsync(2500, "usd", $"Premium support escalation for {ticket.Id}", ct);
        ticket.Status = TicketStatus.WaitingPayment;
        ticket.PaymentId = intent.PaymentId;
        _store.Update(ticket);
        return new { ticket.Id, ticket.Status, payment = intent };
    }

    public async Task<SupportTicket> ConfirmPaymentAsync(Guid ticketId, CancellationToken ct = default)
    {
        var ticket = _store.Get(ticketId) ?? throw new InvalidOperationException("Ticket not found.");
        if (string.IsNullOrWhiteSpace(ticket.PaymentId)) throw new InvalidOperationException("No payment on ticket.");
        await _payments.ConfirmTestPaymentAsync(ticket.PaymentId, ct);
        ticket.Status = TicketStatus.Resolved;
        ticket.Turns.Add(new ChatTurn { Role = "system", Content = "Premium escalation fee captured (test/mock). Priority queue unlocked." });
        _store.Update(ticket);
        return ticket;
    }
}
