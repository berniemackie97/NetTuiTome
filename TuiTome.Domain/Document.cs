
namespace TuiTome.Domain
{
    public sealed record Document(DocumentID Id, string Path, string Mime, string Content);
}
