// 
// Author:  Ilia Margalitadze
// Date:    2026-Mar-10
//
// This file is a part of a sample playground project designed to share knowledge or some approaches
// of using the technology. The author is not making any guarantees the project will work at a later
// date or your environment, considering always changing technology landscape. You are free to use the
// file or project in any capacity and assume all potential risks.
//

using DocIntelligence.Core.Interfaces;
using DocIntelligence.Core.Models;
using DocIntelligence.Core.Services;
using Microsoft.Extensions.Logging;

namespace DocIntelligence.Infrastructure.AI;

public sealed class ExtractionValidator : IExtractionValidator
{
    private static string [] _supportedDateFieldNames = {
        "InvoiceDate", 
        "DueDate", 
        "ContractDate", 
        "EffectiveDate", 
        "ExpiryDate", 
        "Date", 
        "DateOfBirth", 
        "RecordDate",
        "StatementPeriod"
    };

    private static string[] _supportedDateFormats = { 
        "yyyy-MM-dd", 
        "dd/MM/yyyy", 
        "MM/dd/yyyy", 
        "dd-MM-yyyy", 
        "MMMM dd, yyyy", 
        "dd MMMM yyyy", 
        "MMM dd, yyyy"
    };

    private static string[] _supportedMoneyFields = {
        "TotalAmount", 
        "Subtotal", 
        "TaxAmount", 
        "ContractValue", 
        "OpeningBalance", 
        "ClosingBalance", 
        "TotalCredits", 
        "TotalDebits"
    };

    private static readonly string[] _requiredFields = {
        "InvoiceDate", 
        "DueDate", 
        "TotalAmount", 
        "Currency",
        "Email"
    };

    private readonly ILogger<ExtractionValidator> _logger;

    public ExtractionValidator(ILogger<ExtractionValidator> logger)
    {
        _logger = logger;
    }

    public Task<List<ValidationIssue>> ValidateAsync(DocumentType documentType, Dictionary<string, string> fields, CancellationToken ct = default)
    {
        var issues = new List<ValidationIssue>();
        var schema = DocumentSchemaRegistry.GetSchema(documentType);

        foreach (var field in schema.Where(f => f.Required))
        {
            if (fields.TryGetValue(field.Name, out var value) == false || String.IsNullOrWhiteSpace(value))
            {
                issues.Add(new ValidationIssue
                {
                    Field = field.Name,
                    Message = $"The required field '{field.Name}' is missing or empty.",
                    Severity = IssueSeverity.Error
                });
            }
        }

        foreach (var dateField in _supportedDateFieldNames)
        {
            if (fields.TryGetValue(dateField, out var dateStr) && String.IsNullOrWhiteSpace(dateStr) == false)
            {
                if (TryParseDate(dateStr) == false)
                {
                    issues.Add(new ValidationIssue
                    {
                        Field = dateField,
                        Message = $"'{dateStr}' may not be a valid date format.",
                        Severity = IssueSeverity.Warning
                    });
                }
            }
        }

        foreach (var moneyField in _supportedMoneyFields)
        {
            if (fields.TryGetValue(moneyField, out var moneyStr) && String.IsNullOrWhiteSpace(moneyStr) == false)
            {
                var digits = new string(moneyStr.Where(c => Char.IsDigit(c) || c == '.' || c == ',').ToArray());
                
                if (String.IsNullOrEmpty(digits))
                {
                    issues.Add(new ValidationIssue
                    {
                        Field = moneyField,
                        Message = $"'{moneyField}' does not appear to contain a numeric amount.",
                        Severity = IssueSeverity.Warning
                    });
                }
            }
        }

        if (documentType == DocumentType.Invoice)
        {
            if (fields.TryGetValue(_requiredFields[0], out var invalidDate) && fields.TryGetValue(_requiredFields[1], out var dueDate))
            {
                if (TryParseDate(invalidDate, out var inv) && TryParseDate(dueDate, out var due) && due < inv)
                {
                    issues.Add(new ValidationIssue
                    {
                        Field = _requiredFields[1],
                        Message = "The due date should be after the invoice date.",
                        Severity = IssueSeverity.Warning
                    });
                }
            }
        }

        if (fields.TryGetValue(_requiredFields[3], out var currency) && string.IsNullOrWhiteSpace(currency) == false)
        {
            if (currency.Length != 3 || !currency.All(Char.IsLetter))
            {
                issues.Add(new ValidationIssue
                {
                    Field = _requiredFields[3],
                    Message = $"The currency '{currency}' may not be a valid ISO-4217 code.",
                    Severity = IssueSeverity.Info
                });
            }
        }

        if (documentType == DocumentType.Resume && fields.TryGetValue(_requiredFields[4], out var email) && !string.IsNullOrWhiteSpace(email))
        {
            if (!email.Contains('@') || !email.Contains('.'))
            {
                issues.Add(new ValidationIssue
                {
                    Field = _requiredFields[4],
                    Message = $"'{email}' does not appear to be a valid e-mail address.",
                    Severity = IssueSeverity.Warning
                });
            }
        }

        _logger.LogDebug("Validation complete. Issues: {Count}", issues.Count);

        return Task.FromResult(issues);
    }

    private static bool TryParseDate(string value) => TryParseDate(value, out _);

    private static bool TryParseDate(string value, out DateTime result)
    {
        return DateTime.TryParseExact(
            value, 
            _supportedDateFormats, 
            System.Globalization.CultureInfo.InvariantCulture, 
            System.Globalization.DateTimeStyles.None,
            out result)
            || DateTime.TryParse(value, out result);
    }
}
