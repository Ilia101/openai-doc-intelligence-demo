// 
// Author:  Ilia Margalitadze
// Date:    2026-Mar-10
//
// This file is a part of a sample playground project designed to share knowledge or some approaches
// of using the technology. The author is not making any guarantees the project will work at a later
// date or your environment, considering always changing technology landscape. You are free to use the
// file or project in any capacity and assume all potential risks.
//

using Microsoft.Extensions.DependencyInjection;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;

using DocIntelligence.Core.Models;
using DocIntelligence.Infrastructure.AI;

namespace DocIntelligence.Infrastructure.UT
{
    public class SemanticKernelClassifierUnitTest : IDisposable
    {
        private readonly SemanticKernelClassifier _classifier;
        private readonly Kernel _kernel;
        private readonly SimpleLogger<SemanticKernelClassifier> _logger;
        private readonly MockChatCompletionService _mockChatService;

        public SemanticKernelClassifierUnitTest()
        {
            _logger = new SimpleLogger<SemanticKernelClassifier>();
            _mockChatService = new MockChatCompletionService();
            
            var builder = Kernel.CreateBuilder();
            
            builder.Services.AddSingleton<IChatCompletionService>(_mockChatService);
            
            _kernel = builder.Build();
            
            _classifier = new SemanticKernelClassifier(_kernel, _logger);
        }

        public void Dispose()
        {
            _mockChatService?.Dispose();
        }

        private void SetResponse(string responseJson)
        {
            _mockChatService.ResponseJson = responseJson;
        }

        private class MockChatCompletionService : IChatCompletionService
        {
            public string ResponseJson { get; set; } = @"{""type"":""Invoice"",""confidence"":0.95}";
            
            public IReadOnlyDictionary<string, object?> Attributes => new Dictionary<string, object?>();

            public async Task<IReadOnlyList<ChatMessageContent>> GetChatMessageContentsAsync(
                ChatHistory chatHistory,
                PromptExecutionSettings? executionSettings = null,
                Kernel? kernel = null,
                CancellationToken cancellationToken = default)
            {
                await Task.CompletedTask;

                var content = new ChatMessageContent(AuthorRole.Assistant, ResponseJson);
                
                return new List<ChatMessageContent> { content }.AsReadOnly();
            }

            public IAsyncEnumerable<StreamingChatMessageContent> GetStreamingChatMessageContentsAsync(
                ChatHistory chatHistory,
                PromptExecutionSettings? executionSettings = null,
                Kernel? kernel = null,
                CancellationToken cancellationToken = default)
            {
                throw new NotImplementedException();
            }

            public void Dispose() { }
        }

        #region Document Classification Tests

        [Fact]
        public async Task ClassifyAsync_ValidInvoiceDocument_ReturnsInvoiceType()
        {
            // Arrange
            SetResponse(@"{""type"":""Invoice"",""confidence"":0.95}");
            var upload = new DocumentUpload { FileName = "invoice.pdf", ContentType = "application/pdf", Content = new byte[] { 1, 2, 3 }, SizeBytes = 3 };

            // Act
            var (documentType, confidence) = await _classifier.ClassifyAsync(upload);

            // Assert
            Assert.Equal(DocumentType.Invoice, documentType);
            Assert.Equal(0.95, confidence);
        }

        [Fact]
        public async Task ClassifyAsync_ValidContractDocument_ReturnsContractType()
        {
            // Arrange
            SetResponse(@"{""type"":""Contract"",""confidence"":0.92}");
            var upload = new DocumentUpload { FileName = "contract.pdf", ContentType = "application/pdf", Content = new byte[] { 1, 2, 3 }, SizeBytes = 3 };

            // Act
            var (documentType, confidence) = await _classifier.ClassifyAsync(upload);

            // Assert
            Assert.Equal(DocumentType.Contract, documentType);
            Assert.Equal(0.92, confidence);
        }

        [Fact]
        public async Task ClassifyAsync_ValidReceiptDocument_ReturnsReceiptType()
        {
            // Arrange
            SetResponse(@"{""type"":""Receipt"",""confidence"":0.88}");
            var upload = new DocumentUpload { FileName = "receipt.pdf", ContentType = "application/pdf", Content = new byte[] { 1, 2, 3 }, SizeBytes = 3 };

            // Act
            var (documentType, confidence) = await _classifier.ClassifyAsync(upload);

            // Assert
            Assert.Equal(DocumentType.Receipt, documentType);
            Assert.Equal(0.88, confidence);
        }

        [Fact]
        public async Task ClassifyAsync_ValidResumeDocument_ReturnsResumeType()
        {
            // Arrange
            SetResponse(@"{""type"":""Resume"",""confidence"":0.91}");
            var upload = new DocumentUpload { FileName = "resume.pdf", ContentType = "application/pdf", Content = new byte[] { 1, 2, 3 }, SizeBytes = 3 };

            // Act
            var (documentType, confidence) = await _classifier.ClassifyAsync(upload);

            // Assert
            Assert.Equal(DocumentType.Resume, documentType);
            Assert.Equal(0.91, confidence);
        }

        [Fact]
        public async Task ClassifyAsync_ValidMedicalRecordDocument_ReturnsMedicalRecordType()
        {
            // Arrange
            SetResponse(@"{""type"":""MedicalRecord"",""confidence"":0.87}");
            var upload = new DocumentUpload { FileName = "medical.pdf", ContentType = "application/pdf", Content = new byte[] { 1, 2, 3 }, SizeBytes = 3 };

            // Act
            var (documentType, confidence) = await _classifier.ClassifyAsync(upload);

            // Assert
            Assert.Equal(DocumentType.MedicalRecord, documentType);
            Assert.Equal(0.87, confidence);
        }

        [Fact]
        public async Task ClassifyAsync_ValidIdDocumentDocument_ReturnsIdDocumentType()
        {
            // Arrange
            SetResponse(@"{""type"":""IdDocument"",""confidence"":0.93}");
            var upload = new DocumentUpload { FileName = "passport.pdf", ContentType = "application/pdf", Content = new byte[] { 1, 2, 3 }, SizeBytes = 3 };

            // Act
            var (documentType, confidence) = await _classifier.ClassifyAsync(upload);

            // Assert
            Assert.Equal(DocumentType.IdDocument, documentType);
            Assert.Equal(0.93, confidence);
        }

        [Fact]
        public async Task ClassifyAsync_ValidBankStatementDocument_ReturnsBankStatementType()
        {
            // Arrange
            SetResponse(@"{""type"":""BankStatement"",""confidence"":0.89}");
            var upload = new DocumentUpload { FileName = "statement.pdf", ContentType = "application/pdf", Content = new byte[] { 1, 2, 3 }, SizeBytes = 3 };

            // Act
            var (documentType, confidence) = await _classifier.ClassifyAsync(upload);

            // Assert
            Assert.Equal(DocumentType.BankStatement, documentType);
            Assert.Equal(0.89, confidence);
        }

        [Fact]
        public async Task ClassifyAsync_ValidReportDocument_ReturnsReportType()
        {
            // Arrange
            SetResponse(@"{""type"":""Report"",""confidence"":0.86}");
            var upload = new DocumentUpload { FileName = "report.pdf", ContentType = "application/pdf", Content = new byte[] { 1, 2, 3 }, SizeBytes = 3 };

            // Act
            var (documentType, confidence) = await _classifier.ClassifyAsync(upload);

            // Assert
            Assert.Equal(DocumentType.Report, documentType);
            Assert.Equal(0.86, confidence);
        }

        [Fact]
        public async Task ClassifyAsync_UnrecognizedDocument_ReturnsUnknownType()
        {
            // Arrange
            SetResponse(@"{""type"":""Unknown"",""confidence"":0.50}");
            var upload = new DocumentUpload { FileName = "unknown.pdf", ContentType = "application/pdf", Content = new byte[] { 1, 2, 3 }, SizeBytes = 3 };

            // Act
            var (documentType, confidence) = await _classifier.ClassifyAsync(upload);

            // Assert
            Assert.Equal(DocumentType.Unknown, documentType);
            Assert.Equal(0.50, confidence);
        }

        #endregion

        #region Image Content Tests

        [Theory]
        [InlineData("image/jpeg")]
        [InlineData("image/png")]
        [InlineData("image/gif")]
        [InlineData("image/webp")]
        [InlineData("image/bmp")]
        [InlineData("image/tiff")]
        public async Task ClassifyAsync_ImageContentTypes_HandledAsImages(string contentType)
        {
            // Arrange
            SetResponse(@"{""type"":""Invoice"",""confidence"":0.95}");
            var upload = new DocumentUpload { FileName = "document.jpg", ContentType = contentType, Content = new byte[] { 1, 2, 3 }, SizeBytes = 3 };

            // Act
            var (documentType, confidence) = await _classifier.ClassifyAsync(upload);

            // Assert
            Assert.Equal(DocumentType.Invoice, documentType);
            Assert.Equal(0.95, confidence);
        }

        #endregion

        #region Confidence Score Tests

        [Theory]
        [InlineData(0.0)]
        [InlineData(0.25)]
        [InlineData(0.50)]
        [InlineData(0.75)]
        [InlineData(1.0)]
        public async Task ClassifyAsync_VariousConfidenceScores_ParsedCorrectly(double confidence)
        {
            // Arrange
            SetResponse($@"{{""type"":""Invoice"",""confidence"":{confidence}}}");
            var upload = new DocumentUpload { FileName = "test.pdf", ContentType = "application/pdf", Content = new byte[] { 1, 2, 3 }, SizeBytes = 3 };

            // Act
            var (_, parsedConfidence) = await _classifier.ClassifyAsync(upload);

            // Assert
            Assert.Equal(confidence, parsedConfidence);
        }

        #endregion

        #region JSON Response Parsing Tests

        [Fact]
        public async Task ClassifyAsync_JsonWithMarkdownFormatting_ParsesSuccessfully()
        {
            // Arrange
            SetResponse("```json\r\n{\"type\":\"Invoice\",\"confidence\":0.95}\r\n```");
            var upload = new DocumentUpload { FileName = "test.pdf", ContentType = "application/pdf", Content = new byte[] { 1, 2, 3 }, SizeBytes = 3 };

            // Act
            var (documentType, confidence) = await _classifier.ClassifyAsync(upload);

            // Assert
            Assert.Equal(DocumentType.Invoice, documentType);
            Assert.Equal(0.95, confidence);
        }

        [Fact]
        public async Task ClassifyAsync_JsonWithExtraWhitespace_ParsesSuccessfully()
        {
            // Arrange
            SetResponse("\r\n\r\n{\"type\":\"Contract\",\"confidence\":0.92}\r\n\r\n");
            var upload = new DocumentUpload { FileName = "test.pdf", ContentType = "application/pdf", Content = new byte[] { 1, 2, 3 }, SizeBytes = 3 };

            // Act
            var (documentType, confidence) = await _classifier.ClassifyAsync(upload);

            // Assert
            Assert.Equal(DocumentType.Contract, documentType);
            Assert.Equal(0.92, confidence);
        }

        [Fact]
        public async Task ClassifyAsync_CaseInsensitiveDocumentType_ParsedCorrectly()
        {
            // Arrange
            SetResponse(@"{""type"":""invoice"",""confidence"":0.95}");
            var upload = new DocumentUpload { FileName = "test.pdf", ContentType = "application/pdf", Content = new byte[] { 1, 2, 3 }, SizeBytes = 3 };

            // Act
            var (documentType, confidence) = await _classifier.ClassifyAsync(upload);

            // Assert
            Assert.Equal(DocumentType.Invoice, documentType);
            Assert.Equal(0.95, confidence);
        }

        [Fact]
        public async Task ClassifyAsync_CaseMixedDocumentType_ParsedCorrectly()
        {
            // Arrange
            SetResponse(@"{""type"":""RECEIPT"",""confidence"":0.88}");
            var upload = new DocumentUpload { FileName = "test.pdf", ContentType = "application/pdf", Content = new byte[] { 1, 2, 3 }, SizeBytes = 3 };

            // Act
            var (documentType, confidence) = await _classifier.ClassifyAsync(upload);

            // Assert
            Assert.Equal(DocumentType.Receipt, documentType);
            Assert.Equal(0.88, confidence);
        }

        #endregion

        #region Error Handling Tests

        [Fact]
        public async Task ClassifyAsync_InvalidJsonResponse_ReturnsUnknownWithDefaultConfidence()
        {
            // Arrange
            SetResponse(@"{""invalid"": ""json"", ""no"": ""type}");
            var upload = new DocumentUpload { FileName = "test.pdf", ContentType = "application/pdf", Content = new byte[] { 1, 2, 3 }, SizeBytes = 3 };

            // Act
            var (documentType, confidence) = await _classifier.ClassifyAsync(upload);

            // Assert
            Assert.Equal(DocumentType.Unknown, documentType);
            Assert.Equal(0.5, confidence);
        }

        [Fact]
        public async Task ClassifyAsync_MissingTypeProperty_ReturnsUnknown()
        {
            // Arrange
            SetResponse(@"{""confidence"":0.95}");
            var upload = new DocumentUpload { FileName = "test.pdf", ContentType = "application/pdf", Content = new byte[] { 1, 2, 3 }, SizeBytes = 3 };

            // Act
            var (documentType, _) = await _classifier.ClassifyAsync(upload);

            // Assert
            Assert.Equal(DocumentType.Unknown, documentType);
        }

        [Fact]
        public async Task ClassifyAsync_MissingConfidenceProperty_ReturnsUnknown()
        {
            // Arrange
            SetResponse(@"{""type"":""Invoice""}");
            var upload = new DocumentUpload { FileName = "test.pdf", ContentType = "application/pdf", Content = new byte[] { 1, 2, 3 }, SizeBytes = 3 };

            // Act
            var (documentType, _) = await _classifier.ClassifyAsync(upload);

            // Assert
            Assert.Equal(DocumentType.Unknown, documentType);
        }

        [Fact]
        public async Task ClassifyAsync_UnknownDocumentTypeInJson_ReturnsUnknown()
        {
            // Arrange
            SetResponse(@"{""type"":""InvalidType"",""confidence"":0.95}");
            var upload = new DocumentUpload { FileName = "test.pdf", ContentType = "application/pdf", Content = new byte[] { 1, 2, 3 }, SizeBytes = 3 };

            // Act
            var (documentType, confidence) = await _classifier.ClassifyAsync(upload);

            // Assert
            Assert.Equal(DocumentType.Unknown, documentType);
            Assert.Equal(0.5, confidence);
        }

        [Fact]
        public async Task ClassifyAsync_EmptyJsonResponse_ReturnsUnknownWithDefaultConfidence()
        {
            // Arrange
            SetResponse("{}");
            var upload = new DocumentUpload { FileName = "test.pdf", ContentType = "application/pdf", Content = new byte[] { 1, 2, 3 }, SizeBytes = 3 };

            // Act
            var (documentType, confidence) = await _classifier.ClassifyAsync(upload);

            // Assert
            Assert.Equal(DocumentType.Unknown, documentType);
            Assert.Equal(0.5, confidence);
        }

        [Fact]
        public async Task ClassifyAsync_NullJsonResponse_ReturnsUnknownWithDefaultConfidence()
        {
            // Arrange
            SetResponse("");
            var upload = new DocumentUpload { FileName = "test.pdf", ContentType = "application/pdf", Content = new byte[] { 1, 2, 3 }, SizeBytes = 3 };

            // Act
            var (documentType, confidence) = await _classifier.ClassifyAsync(upload);

            // Assert
            Assert.Equal(DocumentType.Unknown, documentType);
            Assert.Equal(0.5, confidence);
        }

        [Fact]
        public async Task ClassifyAsync_MalformedJson_ReturnsUnknown()
        {
            // Arrange
            SetResponse("not a json at all");
            var upload = new DocumentUpload { FileName = "test.pdf", ContentType = "application/pdf", Content = new byte[] { 1, 2, 3 }, SizeBytes = 3 };

            // Act
            var (documentType, confidence) = await _classifier.ClassifyAsync(upload);

            // Assert
            Assert.Equal(DocumentType.Unknown, documentType);
            Assert.Equal(0.5, confidence);
        }

        #endregion

        #region Document Size Tests

        [Fact]
        public async Task ClassifyAsync_SmallDocument_ClassifiesSuccessfully()
        {
            // Arrange
            SetResponse(@"{""type"":""Invoice"",""confidence"":0.95}");
            var upload = new DocumentUpload { FileName = "small.pdf", ContentType = "application/pdf", Content = new byte[] { 1 }, SizeBytes = 1 };

            // Act
            var (documentType, _) = await _classifier.ClassifyAsync(upload);

            // Assert
            Assert.Equal(DocumentType.Invoice, documentType);
        }

        [Fact]
        public async Task ClassifyAsync_LargeDocument_ClassifiesSuccessfully()
        {
            // Arrange
            SetResponse(@"{""type"":""Receipt"",""confidence"":0.88}");
            var largeContent = new byte[1024 * 1024]; // 1MB
            var upload = new DocumentUpload { FileName = "large.pdf", ContentType = "application/pdf", Content = largeContent, SizeBytes = largeContent.Length };

            // Act
            var (documentType, _) = await _classifier.ClassifyAsync(upload);

            // Assert
            Assert.Equal(DocumentType.Receipt, documentType);
        }

        #endregion

        #region File Type Tests

        [Theory]
        [InlineData("document.pdf", "application/pdf")]
        [InlineData("contract.docx", "application/vnd.openxmlformats-officedocument.wordprocessingml.document")]
        [InlineData("spreadsheet.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")]
        [InlineData("presentation.pptx", "application/vnd.openxmlformats-officedocument.presentationml.presentation")]
        public async Task ClassifyAsync_VariousFileTypes_ClassifiesSuccessfully(string fileName, string contentType)
        {
            // Arrange
            SetResponse(@"{""type"":""Invoice"",""confidence"":0.95}");
            var upload = new DocumentUpload { FileName = fileName, ContentType = contentType, Content = new byte[] { 1, 2, 3 }, SizeBytes = 3 };

            // Act
            var (documentType, confidence) = await _classifier.ClassifyAsync(upload);

            // Assert
            Assert.Equal(DocumentType.Invoice, documentType);
            Assert.Equal(0.95, confidence);
        }

        #endregion

        #region Cancellation Tests

        [Fact]
        public async Task ClassifyAsync_WithCancellationToken_CompletsSuccessfully()
        {
            // Arrange
            SetResponse(@"{""type"":""Invoice"",""confidence"":0.95}");
            var upload = new DocumentUpload { FileName = "test.pdf", ContentType = "application/pdf", Content = new byte[] { 1, 2, 3 }, SizeBytes = 3 };
            var cancellationToken = CancellationToken.None;

            // Act
            var (documentType, confidence) = await _classifier.ClassifyAsync(upload, cancellationToken);

            // Assert
            Assert.Equal(DocumentType.Invoice, documentType);
            Assert.Equal(0.95, confidence);
        }

        #endregion

        #region Edge Cases

        [Fact]
        public async Task ClassifyAsync_AllDocumentTypesInSequence_ClassifyCorrectly()
        {
            // Arrange
            var documentTypes = new[]
            {
                (DocumentType.Invoice, "Invoice"),
                (DocumentType.Contract, "Contract"),
                (DocumentType.Receipt, "Receipt"),
                (DocumentType.MedicalRecord, "MedicalRecord"),
                (DocumentType.IdDocument, "IdDocument"),
                (DocumentType.BankStatement, "BankStatement"),
                (DocumentType.Resume, "Resume"),
                (DocumentType.Report, "Report"),
                (DocumentType.Unknown, "Unknown")
            };

            // Act & Assert
            foreach (var (expectedType, typeName) in documentTypes)
            {
                SetResponse($@"{{""type"":""{typeName}"",""confidence"":0.90}}");
                var upload = new DocumentUpload { FileName = "test.pdf", ContentType = "application/pdf", Content = new byte[] { 1, 2, 3 }, SizeBytes = 3 };

                var (documentType, _) = await _classifier.ClassifyAsync(upload);

                Assert.Equal(expectedType, documentType);
            }
        }

        #endregion
    }
}
