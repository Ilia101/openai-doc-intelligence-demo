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

namespace DocIntelligence.Core.Interfaces;

public interface IExtractionValidator
{
    Task<List<ValidationIssue>> ValidateAsync(DocumentType documentType, Dictionary<string, string> fields, CancellationToken ct = default);
}
