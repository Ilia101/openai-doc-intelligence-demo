// 
// Author:  Ilia Margalitadze
// Date:    2026-Mar-10
//
// This file is a part of a sample playground project designed to share knowledge or some approaches
// of using the technology. The author is not making any guarantees the project will work at a later
// date or your environment, considering always changing technology landscape. You are free to use the
// file or project in any capacity and assume all potential risks.
//

using DocIntelligence.Core.Models;

namespace DocIntelligence.Core.Services;

public static class DocumentSchemaRegistry
{
    private static readonly Dictionary<DocumentType, List<FieldSchema>> _schemas = new()
    {
        [DocumentType.Invoice] = new()
        {
            new("InvoiceNumber", "Invoice or reference number", Required: true),
            new("InvoiceDate", "Date the invoice was issued", Required: true),
            new("DueDate", "Payment due date", Required: false),
            new("VendorName", "Name of the vendor / supplier", Required: true),
            new("VendorAddress", "Full address of the vendor", Required: false),
            new("ClientName", "Name of the billed client", Required: true),
            new("ClientAddress", "Full address of the client", Required: false),
            new("Subtotal", "Amount before tax", Required: false),
            new("TaxAmount", "Tax amount", Required: false),
            new("TotalAmount", "Total amount due including tax", Required: true),
            new("Currency", "Currency code e.g. USD EUR GBP", Required: true),
            new("PaymentTerms", "Payment terms e.g. Net 30", Required: false),
            new("LineItems", "Comma-separated list of line items", Required: false),
        },
        [DocumentType.Contract] = new()
        {
            new("ContractTitle", "Title or name of the contract", Required: true),
            new("ContractDate", "Date the contract was signed/issued", Required: true),
            new("EffectiveDate", "Date the contract takes effect", Required: false),
            new("ExpiryDate", "Contract expiry or end date", Required: false),
            new("Party1Name", "First party full legal name", Required: true),
            new("Party2Name", "Second party full legal name", Required: true),
            new("ContractValue", "Total contract value if stated", Required: false),
            new("Currency", "Currency code", Required: false),
            new("Jurisdiction", "Governing law / jurisdiction", Required: false),
            new("PaymentTerms", "Payment terms or schedule", Required: false),
            new("TerminationClause", "Summary of termination clause", Required: false),
        },
        [DocumentType.Receipt] = new()
        {
            new("ReceiptNumber", "Receipt or transaction number", Required: false),
            new("Date", "Date of transaction", Required: true),
            new("MerchantName", "Merchant or store name", Required: true),
            new("MerchantAddress", "Merchant address", Required: false),
            new("Items", "Purchased items comma-separated", Required: false),
            new("Subtotal", "Amount before tax", Required: false),
            new("TaxAmount", "Tax amount", Required: false),
            new("TotalAmount", "Total amount paid", Required: true),
            new("Currency", "Currency code", Required: true),
            new("PaymentMethod", "Payment method e.g. Visa, Cash", Required: false),
        },
        [DocumentType.MedicalRecord] = new()
        {
            new("PatientName", "Full name of the patient", Required: true),
            new("DateOfBirth", "Patient date of birth", Required: false),
            new("RecordDate", "Date of the medical record", Required: true),
            new("Provider", "Healthcare provider name", Required: true),
            new("Diagnosis", "Primary diagnosis or findings", Required: true),
            new("Medications", "Prescribed medications list", Required: false),
            new("Procedures", "Procedures performed", Required: false),
            new("Notes", "Clinical notes summary", Required: false),
        },
        [DocumentType.IdDocument] = new()
        {
            new("DocumentNumber", "ID or passport number", Required: true),
            new("FullName", "Full legal name", Required: true),
            new("DateOfBirth", "Date of birth", Required: true),
            new("ExpiryDate", "Document expiry date", Required: true),
            new("Nationality", "Nationality or issuing country", Required: true),
            new("IssuingAuthority", "Issuing authority or country", Required: false),
        },
        [DocumentType.BankStatement] = new()
        {
            new("AccountHolder", "Account holder full name", Required: true),
            new("AccountNumber", "Account number (masked if partial)", Required: true),
            new("Bank", "Bank name", Required: true),
            new("StatementPeriod", "Statement period start – end", Required: true),
            new("OpeningBalance", "Opening balance", Required: false),
            new("ClosingBalance", "Closing balance", Required: true),
            new("Currency", "Currency code", Required: true),
            new("TotalCredits", "Total credits in period", Required: false),
            new("TotalDebits", "Total debits in period", Required: false),
        },
        [DocumentType.Resume] = new()
        {
            new("FullName", "Candidate full name", Required: true),
            new("Email", "Email address", Required: true),
            new("Phone", "Phone number", Required: false),
            new("Location", "City / country", Required: false),
            new("CurrentTitle", "Current or most recent job title", Required: false),
            new("TotalExperience", "Estimated years of experience", Required: false),
            new("Skills", "Key skills comma-separated", Required: true),
            new("Education", "Highest education qualification", Required: false),
            new("RecentEmployer", "Most recent employer name", Required: false),
        },
        [DocumentType.Report] = new()
        {
            new("Title", "Report title", Required: true),
            new("Author", "Author or organisation", Required: false),
            new("Date", "Report date", Required: true),
            new("Summary", "Executive summary (2-3 sentences)", Required: true),
            new("KeyFindings", "Key findings comma-separated", Required: false),
            new("Recommendations", "Recommendations comma-separated", Required: false),
        },
        [DocumentType.Unknown] = new()
        {
            new("DocumentTitle", "Title or heading of the document", Required: false),
            new("Date", "Any date found in the document", Required: false),
            new("MainContent", "Summary of the document content", Required: true),
            new("KeyEntities", "Key names, organisations, or amounts", Required: false),
        }
    };

    public static List<FieldSchema> GetSchema(DocumentType type)
        => _schemas.TryGetValue(type, out var schema) ? schema : _schemas[DocumentType.Unknown];

    public static string BuildFieldList(DocumentType type)
    {
        var schema = GetSchema(type);

        return string.Join("\n", schema.Select(f =>
            $"- {f.Name}: {f.Description}{(f.Required ? " [REQUIRED]" : "")}"));
    }
}
