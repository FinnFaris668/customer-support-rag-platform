# Integration architecture (no paid services required)

These solutions use **ports & adapters**. Runtime defaults are free local/mock adapters so demos run offline.

| Port | Default (free) | Optional upgrade (still $0 to start) |
|---|---|---|
| `IWorkdayClient` | Seeded `MockWorkdayClient` (workers, orgs, leave) | Real REST against a Workday **trial/sandbox** tenant via `Workday:*` config |
| `IAzureAiClient` | `LocalAzureAiClient` (deterministic extract/RAG) | Azure AI Foundry / Document Intelligence **free tier** via `AzureAi:*` |
| `IPaymentGateway` | `MockPaymentGateway` | **Stripe test mode** (`sk_test_…` / `pk_test_…`) — no charges |

## Domain mapping

| Solution | Workday | Azure AI | Payments |
|---|---|---|---|
| `customer-support-rag-platform` | Resolve employee for HR tickets | Grounded support answers | Case fee / premium escalation (test) |
| `medical-form-intake-platform` | — | Document/form field extraction | Per-form processing charge (test) |
| `agent-session-control-plane` | Provision operator identity | Session agent replies | Billable session checkout (test) |
| `oncology-knowledge-agent` | Clinician directory lookup | Oncology KB Q&A | — |

Empty API keys keep mocks. Never commit secrets.
