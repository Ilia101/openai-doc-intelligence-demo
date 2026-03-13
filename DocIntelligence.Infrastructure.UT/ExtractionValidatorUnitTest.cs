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
using DocIntelligence.Infrastructure.AI;

namespace DocIntelligence.Infrastructure.UT
{
    public class ExtractionValidatorUnitTest
    {
        private readonly SimpleLogger<ExtractionValidator> _logger;
        private readonly IExtractionValidator _validator;

        public ExtractionValidatorUnitTest()
        {
            _logger = new SimpleLogger<ExtractionValidator>();
            _validator = new ExtractionValidator(_logger);
        }

        #region Invoice Tests

        [Fact]
        public async Task ValidateAsync_Invoice_AllRequiredFieldsValid_NoErrors()
        {
            // Arrange
            var fields = new Dictionary<string, string>
            {
                { "InvoiceNumber", "INV-2024-001" },
                { "InvoiceDate", "2024-01-15" },
                { "VendorName", "Acme Corp" },
                { "ClientName", "XYZ Ltd" },
                { "TotalAmount", "1500.00" },
                { "Currency", "USD" }
            };

            // Act
            var issues = await _validator.ValidateAsync(DocumentType.Invoice, fields);

            // Assert
            Assert.DoesNotContain(issues, i => i.Severity == IssueSeverity.Error);
        }

        [Fact]
        public async Task ValidateAsync_Invoice_MissingRequiredField_ReturnsError()
        {
            // Arrange
            var fields = new Dictionary<string, string>
            {
                { "InvoiceNumber", "INV-2024-001" },
                { "InvoiceDate", "2024-01-15" },
                { "VendorName", "Acme Corp" },
                // Missing ClientName (required)
                { "TotalAmount", "1500.00" },
                { "Currency", "USD" }
            };

            // Act
            var issues = await _validator.ValidateAsync(DocumentType.Invoice, fields);

            // Assert
            Assert.Contains(issues, i => i.Field == "ClientName" && i.Severity == IssueSeverity.Error);
        }

        [Fact]
        public async Task ValidateAsync_Invoice_InvalidDateFormat_ReturnsWarning()
        {
            // Arrange
            var fields = new Dictionary<string, string>
            {
                { "InvoiceNumber", "INV-2024-001" },
                { "InvoiceDate", "invalid-date-format" },
                { "VendorName", "Acme Corp" },
                { "ClientName", "XYZ Ltd" },
                { "TotalAmount", "1500.00" },
                { "Currency", "USD" }
            };

            // Act
            var issues = await _validator.ValidateAsync(DocumentType.Invoice, fields);

            // Assert
            Assert.Contains(issues, i => i.Field == "InvoiceDate" && i.Severity == IssueSeverity.Warning);
        }

        [Fact]
        public async Task ValidateAsync_Invoice_DueDateBeforeInvoiceDate_ReturnsWarning()
        {
            // Arrange
            var fields = new Dictionary<string, string>
            {
                { "InvoiceNumber", "INV-2024-001" },
                { "InvoiceDate", "2024-01-15" },
                { "DueDate", "2024-01-10" }, // Before invoice date
                { "VendorName", "Acme Corp" },
                { "ClientName", "XYZ Ltd" },
                { "TotalAmount", "1500.00" },
                { "Currency", "USD" }
            };

            // Act
            var issues = await _validator.ValidateAsync(DocumentType.Invoice, fields);

            // Assert
            Assert.Contains(issues, i => i.Field == "DueDate" && i.Severity == IssueSeverity.Warning);
        }

        [Fact]
        public async Task ValidateAsync_Invoice_ValidDueDateAfterInvoiceDate_NoWarning()
        {
            // Arrange
            var fields = new Dictionary<string, string>
            {
                { "InvoiceNumber", "INV-2024-001" },
                { "InvoiceDate", "2024-01-15" },
                { "DueDate", "2024-02-15" }, // After invoice date
                { "VendorName", "Acme Corp" },
                { "ClientName", "XYZ Ltd" },
                { "TotalAmount", "1500.00" },
                { "Currency", "USD" }
            };

            // Act
            var issues = await _validator.ValidateAsync(DocumentType.Invoice, fields);

            // Assert
            Assert.DoesNotContain(issues, i => i.Field == "DueDate" && i.Severity == IssueSeverity.Warning);
        }

        [Fact]
        public async Task ValidateAsync_Invoice_InvalidCurrencyCode_ReturnsInfo()
        {
            // Arrange
            var fields = new Dictionary<string, string>
            {
                { "InvoiceNumber", "INV-2024-001" },
                { "InvoiceDate", "2024-01-15" },
                { "VendorName", "Acme Corp" },
                { "ClientName", "XYZ Ltd" },
                { "TotalAmount", "1500.00" },
                { "Currency", "INVALID123" } // Invalid ISO-4217 code
            };

            // Act
            var issues = await _validator.ValidateAsync(DocumentType.Invoice, fields);

            // Assert
            Assert.Contains(issues, i => i.Field == "Currency" && i.Severity == IssueSeverity.Info);
        }

        [Fact]
        public async Task ValidateAsync_Invoice_ValidCurrencyCode_NoIssue()
        {
            // Arrange
            var fields = new Dictionary<string, string>
            {
                { "InvoiceNumber", "INV-2024-001" },
                { "InvoiceDate", "2024-01-15" },
                { "VendorName", "Acme Corp" },
                { "ClientName", "XYZ Ltd" },
                { "TotalAmount", "1500.00" },
                { "Currency", "EUR" } // Valid ISO-4217 code
            };

            // Act
            var issues = await _validator.ValidateAsync(DocumentType.Invoice, fields);

            // Assert
            Assert.DoesNotContain(issues, i => i.Field == "Currency" && i.Severity == IssueSeverity.Info);
        }

        [Fact]
        public async Task ValidateAsync_Invoice_WithOptionalFields_ValidatesMoney()
        {
            // Arrange
            var fields = new Dictionary<string, string>
            {
                { "InvoiceNumber", "INV-2024-001" },
                { "InvoiceDate", "2024-01-15" },
                { "VendorName", "Acme Corp" },
                { "ClientName", "XYZ Ltd" },
                { "Subtotal", "1000.00" },
                { "TaxAmount", "500.00" },
                { "TotalAmount", "1500.00" },
                { "Currency", "USD" }
            };

            // Act
            var issues = await _validator.ValidateAsync(DocumentType.Invoice, fields);

            // Assert
            Assert.DoesNotContain(issues, i => i.Field == "Subtotal" && i.Severity == IssueSeverity.Warning);
            Assert.DoesNotContain(issues, i => i.Field == "TaxAmount" && i.Severity == IssueSeverity.Warning);
        }

        #endregion

        #region Receipt Tests

        [Fact]
        public async Task ValidateAsync_Receipt_AllRequiredFieldsValid_NoErrors()
        {
            // Arrange
            var fields = new Dictionary<string, string>
            {
                { "Date", "2024-01-15" },
                { "MerchantName", "Local Store" },
                { "TotalAmount", "25.50" },
                { "Currency", "USD" }
            };

            // Act
            var issues = await _validator.ValidateAsync(DocumentType.Receipt, fields);

            // Assert
            Assert.DoesNotContain(issues, i => i.Severity == IssueSeverity.Error);
        }

        [Fact]
        public async Task ValidateAsync_Receipt_InvalidMoneyFormat_ReturnsWarning()
        {
            // Arrange
            var fields = new Dictionary<string, string>
            {
                { "Date", "2024-01-15" },
                { "MerchantName", "Local Store" },
                { "TotalAmount", "INVALID" }, // Non-numeric
                { "Currency", "USD" }
            };

            // Act
            var issues = await _validator.ValidateAsync(DocumentType.Receipt, fields);

            // Assert
            Assert.Contains(issues, i => i.Field == "TotalAmount" && i.Severity == IssueSeverity.Warning);
        }

        [Fact]
        public async Task ValidateAsync_Receipt_MoneyWithCurrencySymbol_ValidatesSuccessfully()
        {
            // Arrange
            var fields = new Dictionary<string, string>
            {
                { "Date", "2024-01-15" },
                { "MerchantName", "Local Store" },
                { "TotalAmount", "$25.50" }, // With currency symbol
                { "Currency", "USD" }
            };

            // Act
            var issues = await _validator.ValidateAsync(DocumentType.Receipt, fields);

            // Assert
            Assert.DoesNotContain(issues, i => i.Field == "TotalAmount" && i.Severity == IssueSeverity.Warning);
        }

        #endregion

        #region Medical Record Tests

        [Fact]
        public async Task ValidateAsync_MedicalRecord_AllRequiredFieldsValid_NoErrors()
        {
            // Arrange
            var fields = new Dictionary<string, string>
            {
                { "PatientName", "John Doe" },
                { "RecordDate", "2024-01-15" },
                { "Provider", "General Hospital" },
                { "Diagnosis", "Common cold" }
            };

            // Act
            var issues = await _validator.ValidateAsync(DocumentType.MedicalRecord, fields);

            // Assert
            Assert.DoesNotContain(issues, i => i.Severity == IssueSeverity.Error);
        }

        [Fact]
        public async Task ValidateAsync_MedicalRecord_InvalidDateOfBirth_ReturnsWarning()
        {
            // Arrange
            var fields = new Dictionary<string, string>
            {
                { "PatientName", "John Doe" },
                { "DateOfBirth", "not-a-date" },
                { "RecordDate", "2024-01-15" },
                { "Provider", "General Hospital" },
                { "Diagnosis", "Common cold" }
            };

            // Act
            var issues = await _validator.ValidateAsync(DocumentType.MedicalRecord, fields);

            // Assert
            Assert.Contains(issues, i => i.Field == "DateOfBirth" && i.Severity == IssueSeverity.Warning);
        }

        [Fact]
        public async Task ValidateAsync_MedicalRecord_ValidDateOfBirth_NoWarning()
        {
            // Arrange
            var fields = new Dictionary<string, string>
            {
                { "PatientName", "John Doe" },
                { "DateOfBirth", "1990-05-20" },
                { "RecordDate", "2024-01-15" },
                { "Provider", "General Hospital" },
                { "Diagnosis", "Common cold" }
            };

            // Act
            var issues = await _validator.ValidateAsync(DocumentType.MedicalRecord, fields);

            // Assert
            Assert.DoesNotContain(issues, i => i.Field == "DateOfBirth" && i.Severity == IssueSeverity.Warning);
        }

        #endregion

        #region Resume Tests

        [Fact]
        public async Task ValidateAsync_Resume_AllRequiredFieldsValid_NoErrors()
        {
            // Arrange
            var fields = new Dictionary<string, string>
            {
                { "FullName", "Jane Smith" },
                { "Email", "jane.smith@example.com" },
                { "Skills", "C#, Python, JavaScript" }
            };

            // Act
            var issues = await _validator.ValidateAsync(DocumentType.Resume, fields);

            // Assert
            Assert.DoesNotContain(issues, i => i.Severity == IssueSeverity.Error);
        }

        [Fact]
        public async Task ValidateAsync_Resume_InvalidEmailFormat_ReturnsWarning()
        {
            // Arrange
            var fields = new Dictionary<string, string>
            {
                { "FullName", "Jane Smith" },
                { "Email", "invalid-email" }, // Missing @ or .
                { "Skills", "C#, Python, JavaScript" }
            };

            // Act
            var issues = await _validator.ValidateAsync(DocumentType.Resume, fields);

            // Assert
            Assert.Contains(issues, i => i.Field == "Email" && i.Severity == IssueSeverity.Warning);
        }

        [Fact]
        public async Task ValidateAsync_Resume_MissingSkills_ReturnsError()
        {
            // Arrange
            var fields = new Dictionary<string, string>
            {
                { "FullName", "Jane Smith" },
                { "Email", "jane.smith@example.com" }
                // Missing Skills (required)
            };

            // Act
            var issues = await _validator.ValidateAsync(DocumentType.Resume, fields);

            // Assert
            Assert.Contains(issues, i => i.Field == "Skills" && i.Severity == IssueSeverity.Error);
        }

        [Fact]
        public async Task ValidateAsync_Resume_ValidEmailWithSubdomain_NoWarning()
        {
            // Arrange
            var fields = new Dictionary<string, string>
            {
                { "FullName", "Jane Smith" },
                { "Email", "jane@subdomain.example.co.uk" },
                { "Skills", "C#, Python, JavaScript" }
            };

            // Act
            var issues = await _validator.ValidateAsync(DocumentType.Resume, fields);

            // Assert
            Assert.DoesNotContain(issues, i => i.Field == "Email" && i.Severity == IssueSeverity.Warning);
        }

        #endregion

        #region ID Document Tests

        [Fact]
        public async Task ValidateAsync_IdDocument_AllRequiredFieldsValid_NoErrors()
        {
            // Arrange
            var fields = new Dictionary<string, string>
            {
                { "DocumentNumber", "123456789" },
                { "FullName", "John Doe" },
                { "DateOfBirth", "1985-03-15" },
                { "ExpiryDate", "2030-03-15" },
                { "Nationality", "United States" }
            };

            // Act
            var issues = await _validator.ValidateAsync(DocumentType.IdDocument, fields);

            // Assert
            Assert.DoesNotContain(issues, i => i.Severity == IssueSeverity.Error);
        }

        [Fact]
        public async Task ValidateAsync_IdDocument_InvalidDateOfBirth_ReturnsWarning()
        {
            // Arrange
            var fields = new Dictionary<string, string>
            {
                { "DocumentNumber", "123456789" },
                { "FullName", "John Doe" },
                { "DateOfBirth", "15-03-1985X" }, // Invalid format
                { "ExpiryDate", "2030-03-15" },
                { "Nationality", "United States" }
            };

            // Act
            var issues = await _validator.ValidateAsync(DocumentType.IdDocument, fields);

            // Assert
            Assert.Contains(issues, i => i.Field == "DateOfBirth" && i.Severity == IssueSeverity.Warning);
        }

        #endregion

        #region Contract Tests

        [Fact]
        public async Task ValidateAsync_Contract_AllRequiredFieldsValid_NoErrors()
        {
            // Arrange
            var fields = new Dictionary<string, string>
            {
                { "ContractTitle", "Service Agreement" },
                { "ContractDate", "2024-01-01" },
                { "Party1Name", "ABC Corporation" },
                { "Party2Name", "XYZ Services Inc" }
            };

            // Act
            var issues = await _validator.ValidateAsync(DocumentType.Contract, fields);

            // Assert
            Assert.DoesNotContain(issues, i => i.Severity == IssueSeverity.Error);
        }

        [Fact]
        public async Task ValidateAsync_Contract_WithOptionalContractValue_ValidatesMoney()
        {
            // Arrange
            var fields = new Dictionary<string, string>
            {
                { "ContractTitle", "Service Agreement" },
                { "ContractDate", "2024-01-01" },
                { "Party1Name", "ABC Corporation" },
                { "Party2Name", "XYZ Services Inc" },
                { "ContractValue", "250,000.00" },
                { "Currency", "GBP" }
            };

            // Act
            var issues = await _validator.ValidateAsync(DocumentType.Contract, fields);

            // Assert
            Assert.DoesNotContain(issues, i => i.Field == "ContractValue" && i.Severity == IssueSeverity.Warning);
        }

        [Fact]
        public async Task ValidateAsync_Contract_InvalidContractValue_ReturnsWarning()
        {
            // Arrange
            var fields = new Dictionary<string, string>
            {
                { "ContractTitle", "Service Agreement" },
                { "ContractDate", "2024-01-01" },
                { "Party1Name", "ABC Corporation" },
                { "Party2Name", "XYZ Services Inc" },
                { "ContractValue", "NO_VALUE" }
            };

            // Act
            var issues = await _validator.ValidateAsync(DocumentType.Contract, fields);

            // Assert
            Assert.Contains(issues, i => i.Field == "ContractValue" && i.Severity == IssueSeverity.Warning);
        }

        #endregion

        #region Bank Statement Tests

        [Fact]
        public async Task ValidateAsync_BankStatement_AllRequiredFieldsValid_NoErrors()
        {
            // Arrange
            var fields = new Dictionary<string, string>
            {
                { "AccountHolder", "John Doe" },
                { "AccountNumber", "****1234" },
                { "Bank", "National Bank" },
                { "StatementPeriod", "01-Jan-2024 to 31-Jan-2024" },
                { "ClosingBalance", "5000.00" },
                { "Currency", "USD" }
            };

            // Act
            var issues = await _validator.ValidateAsync(DocumentType.BankStatement, fields);

            // Assert
            Assert.DoesNotContain(issues, i => i.Severity == IssueSeverity.Error);
        }

        [Fact]
        public async Task ValidateAsync_BankStatement_InvalidBalance_ReturnsWarning()
        {
            // Arrange
            var fields = new Dictionary<string, string>
            {
                { "AccountHolder", "John Doe" },
                { "AccountNumber", "****1234" },
                { "Bank", "National Bank" },
                { "StatementPeriod", "01-Jan-2024 to 31-Jan-2024" },
                { "ClosingBalance", "INVALID" },
                { "Currency", "USD" }
            };

            // Act
            var issues = await _validator.ValidateAsync(DocumentType.BankStatement, fields);

            // Assert
            Assert.Contains(issues, i => i.Field == "ClosingBalance" && i.Severity == IssueSeverity.Warning);
        }

        [Fact]
        public async Task ValidateAsync_BankStatement_WithOptionalCreditsDebits_ValidatesCorrectly()
        {
            // Arrange
            var fields = new Dictionary<string, string>
            {
                { "AccountHolder", "John Doe" },
                { "AccountNumber", "****1234" },
                { "Bank", "National Bank" },
                { "StatementPeriod", "01-Jan-2024 to 31-Jan-2024" },
                { "OpeningBalance", "1000.00" },
                { "ClosingBalance", "5000.00" },
                { "Currency", "USD" },
                { "TotalCredits", "5000.00" },
                { "TotalDebits", "1000.00" }
            };

            // Act
            var issues = await _validator.ValidateAsync(DocumentType.BankStatement, fields);

            // Assert
            Assert.DoesNotContain(issues, i => i.Field == "TotalCredits" && i.Severity == IssueSeverity.Warning);
            Assert.DoesNotContain(issues, i => i.Field == "TotalDebits" && i.Severity == IssueSeverity.Warning);
        }

        #endregion

        #region Report Tests

        [Fact]
        public async Task ValidateAsync_Report_AllRequiredFieldsValid_NoErrors()
        {
            // Arrange
            var fields = new Dictionary<string, string>
            {
                { "Title", "Annual Financial Report" },
                { "Date", "2024-01-31" },
                { "Summary", "This report covers the financial performance for the year ended December 31, 2023." }
            };

            // Act
            var issues = await _validator.ValidateAsync(DocumentType.Report, fields);

            // Assert
            Assert.DoesNotContain(issues, i => i.Severity == IssueSeverity.Error);
        }

        #endregion

        #region Date Format Tests

        [Theory]
        [InlineData("2024-01-15")]    // yyyy-MM-dd
        [InlineData("15/01/2024")]    // dd/MM/yyyy
        [InlineData("01/15/2024")]    // MM/dd/yyyy
        [InlineData("15-01-2024")]    // dd-MM-yyyy
        [InlineData("January 15, 2024")] // MMMM dd, yyyy
        [InlineData("15 January 2024")]  // dd MMMM yyyy
        [InlineData("Jan 15, 2024")]     // MMM dd, yyyy
        public async Task ValidateAsync_SupportedDateFormats_AllValid(string dateString)
        {
            // Arrange
            var fields = new Dictionary<string, string>
            {
                { "Date", dateString },
                { "MerchantName", "Local Store" },
                { "TotalAmount", "25.50" },
                { "Currency", "USD" }
            };

            // Act
            var issues = await _validator.ValidateAsync(DocumentType.Receipt, fields);

            // Assert
            Assert.DoesNotContain(issues, i => i.Field == "Date" && i.Severity == IssueSeverity.Warning);
        }

        #endregion

        #region Edge Cases and Negative Tests

        [Fact]
        public async Task ValidateAsync_EmptyFields_ReturnsErrors()
        {
            // Arrange
            var fields = new Dictionary<string, string>();

            // Act
            var issues = await _validator.ValidateAsync(DocumentType.Invoice, fields);

            // Assert
            Assert.Contains(issues, i => i.Severity == IssueSeverity.Error);
        }

        [Fact]
        public async Task ValidateAsync_WhitespaceOnlyFields_TreatsAsEmpty()
        {
            // Arrange
            var fields = new Dictionary<string, string>
            {
                { "InvoiceNumber", "   " },
                { "InvoiceDate", "\t" },
                { "VendorName", "Acme Corp" },
                { "ClientName", "XYZ Ltd" },
                { "TotalAmount", "1500.00" },
                { "Currency", "USD" }
            };

            // Act
            var issues = await _validator.ValidateAsync(DocumentType.Invoice, fields);

            // Assert
            Assert.Contains(issues, i => i.Field == "InvoiceNumber" && i.Severity == IssueSeverity.Error);
        }

        [Fact]
        public async Task ValidateAsync_NullValueInDictionary_HandledGracefully()
        {
            // Arrange
            var fields = new Dictionary<string, string>
            {
                { "InvoiceNumber", null! },
                { "InvoiceDate", "2024-01-15" },
                { "VendorName", "Acme Corp" },
                { "ClientName", "XYZ Ltd" },
                { "TotalAmount", "1500.00" },
                { "Currency", "USD" }
            };

            // Act
            var issues = await _validator.ValidateAsync(DocumentType.Invoice, fields);

            // Assert
            Assert.Contains(issues, i => i.Field == "InvoiceNumber" && i.Severity == IssueSeverity.Error);
        }

        [Fact]
        public async Task ValidateAsync_FieldsNotInSchema_Ignored()
        {
            // Arrange
            var fields = new Dictionary<string, string>
            {
                { "InvoiceNumber", "INV-2024-001" },
                { "InvoiceDate", "2024-01-15" },
                { "VendorName", "Acme Corp" },
                { "ClientName", "XYZ Ltd" },
                { "TotalAmount", "1500.00" },
                { "Currency", "USD" },
                { "UnknownField", "some-value" } // Not in schema
            };

            // Act
            var issues = await _validator.ValidateAsync(DocumentType.Invoice, fields);

            // Assert
            Assert.DoesNotContain(issues, i => i.Field == "UnknownField");
        }

        #endregion

        #region Currency Format Tests

        [Theory]
        [InlineData("USD")]
        [InlineData("EUR")]
        [InlineData("GBP")]
        [InlineData("JPY")]
        [InlineData("CAD")]
        public async Task ValidateAsync_ValidIsoCurrencyCodes_NoIssue(string currencyCode)
        {
            // Arrange
            var fields = new Dictionary<string, string>
            {
                { "Date", "2024-01-15" },
                { "MerchantName", "Local Store" },
                { "TotalAmount", "25.50" },
                { "Currency", currencyCode }
            };

            // Act
            var issues = await _validator.ValidateAsync(DocumentType.Receipt, fields);

            // Assert
            Assert.DoesNotContain(issues, i => i.Field == "Currency" && i.Severity == IssueSeverity.Info);
        }

        [Theory]
        [InlineData("US")]      // Too short
        [InlineData("USDA")]    // Too long
        [InlineData("123")]     // Numbers
        [InlineData("US$")]     // Special character
        public async Task ValidateAsync_InvalidCurrencyCodes_ReturnsInfo(string currencyCode)
        {
            // Arrange
            var fields = new Dictionary<string, string>
            {
                { "Date", "2024-01-15" },
                { "MerchantName", "Local Store" },
                { "TotalAmount", "25.50" },
                { "Currency", currencyCode }
            };

            // Act
            var issues = await _validator.ValidateAsync(DocumentType.Receipt, fields);

            // Assert
            Assert.Contains(issues, i => i.Field == "Currency" && i.Severity == IssueSeverity.Info);
        }

        #endregion

        #region Numeric Format Tests

        [Theory]
        [InlineData("1000")]
        [InlineData("1000.00")]
        [InlineData("1,000.00")]
        [InlineData("$1,000.00")]
        [InlineData("1 000,00")]
        public async Task ValidateAsync_ValidMoneyFormats_NoWarning(string moneyString)
        {
            // Arrange
            var fields = new Dictionary<string, string>
            {
                { "Date", "2024-01-15" },
                { "MerchantName", "Local Store" },
                { "TotalAmount", moneyString },
                { "Currency", "USD" }
            };

            // Act
            var issues = await _validator.ValidateAsync(DocumentType.Receipt, fields);

            // Assert
            Assert.DoesNotContain(issues, i => i.Field == "TotalAmount" && i.Severity == IssueSeverity.Warning);
        }

        [Theory]
        [InlineData("NO_NUMBER")]
        [InlineData("ABC")]
        [InlineData("$")]
        [InlineData("")]
        public async Task ValidateAsync_InvalidMoneyFormats_ReturnsWarning(string moneyString)
        {
            // Arrange
            var fields = new Dictionary<string, string>
            {
                { "Date", "2024-01-15" },
                { "MerchantName", "Local Store" },
                { "TotalAmount", moneyString },
                { "Currency", "USD" }
            };

            // Act
            var issues = await _validator.ValidateAsync(DocumentType.Receipt, fields);

            // Assert
            if (!string.IsNullOrWhiteSpace(moneyString))
            {
                Assert.Contains(issues, i => i.Field == "TotalAmount" && i.Severity == IssueSeverity.Warning);
            }
        }

        #endregion
    }
}
