using Xunit;
using SupportRag.Infrastructure.AzureAi;
using SupportRag.Infrastructure.Payments;
using SupportRag.Infrastructure.Support;
using SupportRag.Infrastructure.Workday;

namespace SupportRag.UnitTests;

public class SupportAgentTests
{
    [Fact]
    public async Task Start_Links_Workday_Worker()
    {
        var svc = new SupportAgentService(new LocalAzureAiClient(), new MockWorkdayClient(), new MockPaymentGateway(), new InMemoryTicketStore());
        var ticket = await svc.StartAsync("VPN issue", "samir.haddad@contoso.com");
        Assert.Equal("W-10102", ticket.WorkerId);
        Assert.Contains("Samir", ticket.WorkerName);
    }

    [Fact]
    public async Task Ask_Returns_Citations()
    {
        var store = new InMemoryTicketStore();
        var svc = new SupportAgentService(new LocalAzureAiClient(), new MockWorkdayClient(), new MockPaymentGateway(), store);
        var ticket = await svc.StartAsync("Password", "amina.rahman@contoso.com");
        ticket = await svc.AskAsync(ticket.Id, "How do I reset my password?");
        Assert.Contains(ticket.Turns, t => t.Role == "assistant" && t.Citations.Count > 0);
    }
}
