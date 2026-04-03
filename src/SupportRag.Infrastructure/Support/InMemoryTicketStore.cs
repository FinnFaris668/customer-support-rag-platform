using System.Collections.Concurrent;
using SupportRag.Domain.Entities;

namespace SupportRag.Infrastructure.Support;

public sealed class InMemoryTicketStore
{
    private readonly ConcurrentDictionary<Guid, SupportTicket> _tickets = new();
    public SupportTicket Add(SupportTicket ticket) { _tickets[ticket.Id] = ticket; return ticket; }
    public SupportTicket? Get(Guid id) => _tickets.TryGetValue(id, out var t) ? t : null;
    public IReadOnlyList<SupportTicket> List() => _tickets.Values.OrderByDescending(t => t.CreatedAt).ToList();
    public void Update(SupportTicket ticket) => _tickets[ticket.Id] = ticket;
}
