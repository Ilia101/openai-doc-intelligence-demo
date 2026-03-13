// 
// Author:  Ilia Margalitadze
// Date:    2026-Mar-10
//
// This file is a part of a sample playground project designed to share knowledge or some approaches
// of using the technology. The author is not making any guarantees the project will work at a later
// date or your environment, considering always changing technology landscape. You are free to use the
// file or project in any capacity and assume all potential risks.
//

using System.Diagnostics;
using DocIntelligence.Core.Interfaces;
using DocIntelligence.Core.Models;
using Microsoft.Extensions.Logging;

namespace DocIntelligence.Core.Services;

public sealed class DocumentIntelligenceService : IDocumentIntelligenceService
{
    private readonly IDocumentClassifier _classifier;
    private readonly IDocumentExtractor _extractor;
    private readonly IExtractionValidator _validator;
    private readonly ILogger<DocumentIntelligenceService> _logger;

    public DocumentIntelligenceService(IDocumentClassifier classifier, IDocumentExtractor extractor, IExtractionValidator validator, ILogger<DocumentIntelligenceService> logger)
    {
        _classifier = classifier;
        _extractor = extractor;
        _validator = validator;
        _logger = logger;
    }

    public async Task<ExtractionResult> ProcessAsync(DocumentUpload upload, Func<ExtractionChunk, Task> onChunk, CancellationToken ct = default)
    {
        var sw = Stopwatch.StartNew();
        var result = new ExtractionResult();

        try
        {
            _logger.LogInformation("Classifying document: {FileName}", upload.FileName);

            await onChunk(new ExtractionChunk { Phase = ProcessingPhase.Classifying, Content = "Analysing document type…" });

            var (docType, confidence) = await _classifier.ClassifyAsync(upload, ct);

            result.DocumentType = docType;
            result.Confidence = confidence;

            await onChunk(new ExtractionChunk { Phase = ProcessingPhase.Classifying, Content = $"Detected: **{docType}** (confidence {confidence:P0})" });

            _logger.LogInformation("Extracting fields from {DocType}", docType);

            await onChunk(new ExtractionChunk { Phase = ProcessingPhase.Extracting, Content = $"Extracting fields for {docType} document…" });

            var rawChunks = new List<string>();
            var accumulatedJson = new System.Text.StringBuilder();

            await foreach (var chunk in _extractor.ExtractStreamAsync(upload, docType, ct))
            {
                rawChunks.Add(chunk.Content);
                accumulatedJson.Append(chunk.Content);

                await onChunk(chunk);
            }

            result.RawChunks = rawChunks;

            result.Fields = ParseExtractedFields(accumulatedJson.ToString());

            _logger.LogInformation("Validating extracted fields");

            await onChunk(new ExtractionChunk { Phase = ProcessingPhase.Validating, Content = "Validating extracted data…" });

            result.Issues = await _validator.ValidateAsync(docType, result.Fields, ct);

            var issueCount = result.Issues.Count;
            await onChunk(new ExtractionChunk
            {
                Phase = ProcessingPhase.Validating,
                Content = issueCount == 0
                    ? "✓ All fields validated successfully"
                    : $"Validation complete — {issueCount} issue(s) found"
            });

            result.Duration = sw.Elapsed;

            await onChunk(new ExtractionChunk {
                Phase = ProcessingPhase.Complete, 
                Content = $"Processing complete in {sw.Elapsed.TotalSeconds:F1}s"
            });

            _logger.LogInformation(
                "Document processed successfully in {Duration}ms. Fields: {FieldCount}",
                sw.ElapsedMilliseconds, result.Fields.Count);

            return result;
        }
        catch (OperationCanceledException)
        {
            _logger.LogWarning("Document processing cancelled.");

            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Document processing failed for {FileName}.", upload.FileName);

            await onChunk(new ExtractionChunk
            {
                Phase = ProcessingPhase.Failed,
                Content = $"Processing failed: {ex.Message}",
                IsError = true
            });

            result.Issues.Add(new ValidationIssue
            {
                Field = "System",
                Message = ex.Message,
                Severity = IssueSeverity.Error
            });

            result.Duration = sw.Elapsed;

            return result;
        }
    }

    private static Dictionary<string, string> ParseExtractedFields(string json)
    {
        var fields = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        
        if (String.IsNullOrWhiteSpace(json))
            return fields;

        try
        {
            var clean = json
                .Replace("```json", "")
                .Replace("```", "")
                .Trim();

            using var doc = System.Text.Json.JsonDocument.Parse(clean);
            foreach (var prop in doc.RootElement.EnumerateObject())
            {
                var value = prop.Value.ValueKind == System.Text.Json.JsonValueKind.String
                    ? prop.Value.GetString() ?? ""
                    : prop.Value.ToString();

                if (String.IsNullOrWhiteSpace(value) == false && value != "null")
                    fields[prop.Name] = value;
            }
        }
        catch
        {
            fields["RawExtraction"] = json;
        }

        return fields;
    }
}
