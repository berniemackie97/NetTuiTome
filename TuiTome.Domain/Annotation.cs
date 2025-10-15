using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace TuiTome.Domain
{
    public abstract record Annotation(DocumentID DocumentID, TextSpan Span, DateTimeOffset CreatedAtUtc);

    public sealed record Highlight(DocumentID DocumentID, TextSpan Span, DateTimeOffset CreatedAtUtc, string? ColorHex)
        : Annotation(DocumentID, Span, CreatedAtUtc);

    public sealed record Underline(DocumentID DocumentID, TextSpan Span, DateTimeOffset CreatedAtUtc)
        : Annotation(DocumentID, Span, CreatedAtUtc);

    public sealed record Bookmark(DocumentID DocumentID, TextSpan Span, DateTimeOffset CreatedAtUtc)
        : Annotation(DocumentID, Span, CreatedAtUtc);

    public sealed record Note : Annotation
    {
        public string Content { get; }
        public Note(DocumentID DocumentID, TextSpan span, DateTimeOffset createdAtUtc, string content)
            : base(DocumentID, span, createdAtUtc)
        {
            if (string.IsNullOrWhiteSpace(content)) throw new ArgumentException("Content cannot be empty.", nameof(content));
            Content = content;
        }
    }
}
