// 
// Author:  Ilia Margalitadze
// Date:    2026-Mar-10
//
// This file is a part of a sample playground project designed to share knowledge or some approaches
// of using the technology. The author is not making any guarantees the project will work at a later
// date or your environment, considering always changing technology landscape. You are free to use the
// file or project in any capacity and assume all potential risks.
//

namespace DocIntelligence.Core.Models;

public class ExtractionResult
{
    public DocumentType DocumentType { get; set; }
    
    public double Confidence { get; set; }
    
    public Dictionary<string, string> Fields { get; set; } = new();
    
    public List<ValidationIssue> Issues { get; set; } = new();
    
    public List<string> RawChunks { get; set; } = new();
    
    public TimeSpan Duration { get; set; }
    
    public bool IsValid => !Issues.Any(i => i.Severity == IssueSeverity.Error);
}
