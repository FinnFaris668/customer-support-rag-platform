using Microsoft.AspNetCore.Mvc;
using SupportRag.Application.Abstractions;
using SupportRag.Infrastructure.Support;

namespace SupportRag.Api.Controllers;

[ApiController]
[Route("api")]
public sealed class SupportController : ControllerBase
{
    private readonly SupportAgentService _agent;
    private readonly IWorkdayClient _workday;
    private readonly InMemoryTicketStore _store;

    public SupportController(SupportAgentService agent, IWorkdayClient workday, InMemoryTicketStore store)
    {
        _agent = agent; _workday = workday; _store = store;
    }

    [HttpGet("workers")]
    public async Task<IActionResult> Workers([FromQuery] string? q, CancellationToken ct)
        => Ok(await _workday.SearchWorkersAsync(q ?? "", ct));

    [HttpGet("tickets")]
    public IActionResult Tickets() => Ok(_store.List());

    public sealed record StartRequest(string Subject, string RequesterEmail);
    [HttpPost("tickets")]
    public async Task<IActionResult> Start([FromBody] StartRequest req, CancellationToken ct)
        => Ok(await _agent.StartAsync(req.Subject, req.RequesterEmail, ct));

    public sealed record AskRequest(string Message);
    [HttpPost("tickets/{id:guid}/messages")]
    public async Task<IActionResult> Ask(Guid id, [FromBody] AskRequest req, CancellationToken ct)
        => Ok(await _agent.AskAsync(id, req.Message, ct));

    [HttpPost("tickets/{id:guid}/escalate")]
    public async Task<IActionResult> Escalate(Guid id, CancellationToken ct)
        => Ok(await _agent.EscalateWithFeeAsync(id, ct));

    [HttpPost("tickets/{id:guid}/confirm-payment")]
    public async Task<IActionResult> Confirm(Guid id, CancellationToken ct)
        => Ok(await _agent.ConfirmPaymentAsync(id, ct));
}
