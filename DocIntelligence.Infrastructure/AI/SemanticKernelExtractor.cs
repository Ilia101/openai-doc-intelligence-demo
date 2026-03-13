// 
// Author:  Ilia Margalitadze
// Date:    2026-Mar-10
//
// This file is a part of a sample playground project designed to share knowledge or some approaches
// of using the technology. The author is not making any guarantees the project will work at a later
// date or your environment, considering always changing technology landscape. You are free to use the
// file or project in any capacity and assume all potential risks.
//

using System.Runtime.CompilerServices;
using System.Text;
using DocIntelligence.Core.Interfaces;
using DocIntelligence.Core.Models;
using DocIntelligence.Core.Services;
using Microsoft.Extensions.Logging;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;

namespace DocIntelligence.Infrastructure.AI;

using Res = Properties.Resources;

public sealed class SemanticKernelExtractor : IDocumentExtractor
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
    private readonly ILogger<SemanticKernelExtractor> _logger;

    public SemanticKernelExtractor(Kernel kernel, ILogger<SemanticKernelExtractor> logger)
    {
        _kernel = kernel;
        _logger = logger;
    }

    public async IAsyncEnumerable<ExtractionChunk> ExtractStreamAsync(DocumentUpload upload, DocumentType documentType, [EnumeratorCancellation] CancellationToken ct = default)
    {
        var chatService = _kernel.GetRequiredService<IChatCompletionService>();
        var history = new ChatHistory();
        var fieldList = DocumentSchemaRegistry.BuildFieldList(documentType);

        history.AddSystemMessage(String.Format(Res.textInstructions, documentType, fieldList));

        var contentItems = new ChatMessageContentItemCollection();

        if (_imageTypes.Contains(upload.ContentType, StringComparer.OrdinalIgnoreCase))
        {
            contentItems.Add(new ImageContent(upload.Content, upload.ContentType));
            contentItems.Add(new TextContent($"Extract all fields from the {documentType} document."));
        }
        else
        {
            contentItems.Add(new TextContent(
                $"Extract all fields from the {documentType} document. " +
                $"File: '{upload.FileName}', size: {upload.SizeBytes / 1024} KB."));
        }

        history.Add(new ChatMessageContent(AuthorRole.User, contentItems));

        var settings = new OpenAIPromptExecutionSettings
        {
            Temperature = 0,
            MaxTokens = 2048
        };

        var accumulated = new StringBuilder();

        await foreach (var part in chatService.GetStreamingChatMessageContentsAsync(history, settings, _kernel, ct))
        {
            if (String.IsNullOrEmpty(part.Content))
                continue;

            accumulated.Append(part.Content);

            yield return new ExtractionChunk
            {
                Phase = ProcessingPhase.Extracting,
                Content = part.Content
            };
        }

        _logger.LogDebug("Extraction stream complete. Total chars: {Chars}", accumulated.Length);
    }
}
