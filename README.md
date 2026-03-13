# DocIntelligence — AI Document Intelligence · Blazor Server

A production-grade .NET 8 Visual Studio solution that uses **GPT-4o** via
**Semantic Kernel** to classify documents, extract structured fields in real
time, and validate results — all from a beautiful Blazor Server UI.

---

## Solution Structure

```
DocIntelligence/
├── DocIntelligence.sln
│
├── DocIntelligence.Core/
│   ├── Models/
│   │   ├── DocumentType.cs
│   │   ├── DocumentUpload.cs
│   │   ├── ExtractionChunk.cs
│   │   ├── ExtractionResult.cs
│   │   ├── FieldSchema.cs
│   │   ├── IssueSeverity.cs
│   │   ├── ProcessingPhase.cs
│   │   └── ValidationIssue.cs
│   ├── Interfaces/
│   │   ├── IDocumentClassifier.cs
│   │   ├── IDocumentExtractor.cs
│   │   ├── IDocumentIntelligenceService.cs
│   │   └── IExtractionValidator.cs
│   └── Services/
│       ├── DocumentSchemaRegistry.cs
│       └── DocumentIntelligenceService.cs
│
├── DocIntelligence.Infrastructure/
│   ├── AI/
│   │   ├── SemanticKernelClassifier.cs
│   │   ├── SemanticKernelExtractor.cs
│   │   └── ExtractionValidator.cs
│   └── InfrastructureServiceExtensions.cs
│
├── DocIntelligence.Infrastructure.UT/ 
│   ├── ExtractionValidatorUnitTest.cs 
│   ├── SemanticKernelClassifierUnitTest.cs
│   └── SimpleLogger.cs
│
└── DocIntelligence.Web/
  ├── Program.cs
  ├── appsettings.json
  ├── Components/
  │   ├── App.razor
  │   ├── Routes.razor
  │   ├── Layout/
  │   │   └── MainLayout.razor
  │   └── Pages/
  │       ├── Home.razor
  │       ├── PhaseStep.razor
  │       └── ResultsPanel.razor
  ├── wwwroot/
  │   ├── css/app.css
  │   └── js/dropzone.js
  └── Properties/
    └── launchSettings.json
```

---

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- Visual Studio 2026
- OpenAI API key with access to `gpt-4o`  
  OR Azure OpenAI deployment of `gpt-4o`

---

## Quick Start

### 1 · Configure your API key

Edit `DocIntelligence.Web/appsettings.json`:

```json
{
  "OpenAI": {
    "ApiKey": "<specify-your-key>",
    "ModelId": "gpt-4o"
  }
}
```

For Azure OpenAI, fill in the `AzureOpenAI` section instead:

```json
{
  "AzureOpenAI": {
    "Endpoint":       "<specify-your-endpoint>",
    "ApiKey":         "<specify-your-key>",
    "DeploymentName": "gpt-4o"
  }
}
```

### 2 · Run

**Visual Studio:**
1. Open `DocIntelligence.sln`
2. Set `DocIntelligence.Web` as startup project
3. Press **F5**

**CLI:**
```bash
cd DocIntelligence.Web
dotnet run
# Open https://localhost:5100
```

---

## How It Works

### Processing Pipeline

```
User uploads document
        │
        ▼
┌─────────────────────────────────────────────────────┐
│  Phase 1 — CLASSIFY                                 │
│  GPT-4o vision analyses the document image/content  │
│  Returns: DocumentType + confidence score           │
└─────────────────────────────────────────────────────┘
        │
        ▼
┌─────────────────────────────────────────────────────┐
│  Phase 2 — EXTRACT (streaming)                      │
│  GPT-4o extracts fields defined in SchemaRegistry   │
│  Streams JSON tokens → UI updates in real time      │
│  Returns: Dictionary<string,string> of fields       │
└─────────────────────────────────────────────────────┘
        │
        ▼
┌─────────────────────────────────────────────────────┐
│  Phase 3 — VALIDATE                                 │
│  Business rules check required fields, dates,       │
│  monetary amounts, cross-field consistency          │
│  Returns: List<ValidationIssue> with severity       │
└─────────────────────────────────────────────────────┘
        │
        ▼
  Results rendered below upload panel
```

### Supported Document Types

| Type           | Fields Extracted                                      |
|----------------|-------------------------------------------------------|
| Invoice        | Number, dates, vendor, client, line items, totals     |
| Contract       | Parties, dates, value, jurisdiction, termination      |
| Receipt        | Merchant, items, amounts, payment method              |
| Medical Record | Patient, provider, diagnosis, medications, notes      |
| ID Document    | Number, name, DOB, expiry, nationality                |
| Bank Statement | Account, bank, period, balances, credits/debits       |
| Resume         | Name, contact, skills, experience, education          |
| Report         | Title, author, summary, findings, recommendations     |
| Unknown        | Title, date, content summary, key entities            |

### Streaming Architecture

The extractor uses `IAsyncEnumerable<ExtractionChunk>` which chains through:

```
GPT-4o streaming API
    → SemanticKernelExtractor (IAsyncEnumerable)
    → DocumentIntelligenceService (callback)
    → Blazor InvokeAsync + StateHasChanged
    → UI live log updates every token
```

No polling, no timers — pure async streaming from model to browser.

---

## Extending the Solution

**Add a new document type:**
1. Add entry to `DocumentType` enum in `DocumentModels.cs`
2. Add field schema to `DocumentSchemaRegistry.cs`
3. Optionally add type-specific validation rules in `ExtractionValidator.cs`
4. Add a CSS badge class in `app.css`

**Swap the AI provider:**
Only `InfrastructureServiceExtensions.cs` needs to change — the Core layer has
zero dependency on Semantic Kernel.

**Add persistence:**
Inject a repository into `DocumentIntelligenceService` and call it after the
pipeline completes. The `ExtractionResult` is fully serializable.

---

## Architecture Notes

- **Clean Architecture** — Core has no infrastructure dependencies
- **Streaming** — `IAsyncEnumerable` propagates tokens from LLM to browser
- **Schema registry** — centralised field definitions used by both extraction prompts and validator
- **Resilience** — classify/extract both catch exceptions and degrade gracefully
- **Cancellation** — `CancellationToken` flows through every async call
- **Blazor Server** — SignalR connection enables true server-push streaming to the UI

---