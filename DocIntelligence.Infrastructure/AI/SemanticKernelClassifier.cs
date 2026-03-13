// 
// Author:  Ilia Margalitadze
// Date:    2026-Mar-10
//
// This file is a part of a sample playground project designed to share knowledge or some approaches
// of using the technology. The author is not making any guarantees the project will work at a later
// date or your environment, considering always changing technology landscape. You are free to use the
// file or project in any capacity and assume all potential risks.
//

using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.Extensions.Logging;

using DocIntelligence.Core.Interfaces;
using DocIntelligence.Core.Models;

namespace DocIntelligence.Infrastructure.AI;

public sealed class SemanticKernelClassifier : IDocumentClassifier
{
    private static readonly string[] _imageTypes = {
        "image/jpeg",
        "image/png",
        "image/gif",
        "image/webp",
        "image/bmp",
        "image/tiff"
    };

    private readonly Kernel _kernel;
    private readonly ILogger<SemanticKernelClassifier> _logger;

    public SemanticKernelClassifier(Kernel kernel, ILogger<SemanticKernelClassifier> logger)
    {
        _kernel = kernel;
        _logger = logger;
    }

    public async Task<(DocumentType Type, double Confidence)> ClassifyAsync(DocumentUpload upload, CancellationToken ct = default)
    {
        try
        {
            var chatService = _kernel.GetRequiredService<IChatCompletionService>();
            var history = new ChatHistory();

            history.AddSystemMessage(
                """
                You are a document classification expert.
                Classify the provided document into exactly one of these types:
                Invoice, Contract, MedicalRecord, IdDocument, Receipt, BankStatement, Resume, Report, Unknown.

                Respond ONLY with a JSON object in this exact format (no markdown, no explanation):
                {"type":"Invoice","confidence":0.95}

                Use confidence between 0.0 and 1.0. Be precise.
                """);

            var contentItems = new ChatMessageContentItemCollection();

            if (_imageTypes.Contains(upload.ContentType, StringComparer.OrdinalIgnoreCase))
            {
                contentItems.Add(new ImageContent(upload.Content, upload.ContentType));
                contentItems.Add(new TextContent("Classify this document."));
            }
            else
            {
                var hint = $"Document file: '{upload.FileName}', size: {upload.SizeBytes / 1024} KB.";
                contentItems.Add(new TextContent(hint + " Classify this document based on the filename and context."));
            }

            history.Add(new ChatMessageContent(AuthorRole.User, contentItems));

            var response = await chatService.GetChatMessageContentAsync(history, cancellationToken: ct);
            var json = response.Content ?? "{}";

            return ParseClassificationResponse(json);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Classification failed, defaulting to Unknown");

            return (DocumentType.Unknown, 0.0);
        }
    }

    private static (DocumentType, double) ParseClassificationResponse(string json)
    {
        try
        {
            var clean = json.Replace("```json", "").Replace("```", "").Trim();
            using var doc  = System.Text.Json.JsonDocument.Parse(clean);
            var root       = doc.RootElement;
            var typeStr    = root.GetProperty("type").GetString() ?? "Unknown";
            var confidence = root.GetProperty("confidence").GetDouble();

            if (Enum.TryParse<DocumentType>(typeStr, ignoreCase: true, out var docType))
                return (docType, confidence);
        }
        catch { /* fall through */ }

        return (DocumentType.Unknown, 0.5);
    }
}
