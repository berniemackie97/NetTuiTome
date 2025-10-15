using TuiTome.Domain;

namespace TuiTome.Application.Ports
{
    public interface IDocumentLoader
    {
        bool CanLoad(string path);
        Task<Document> LoadAsync(string path, CancellationToken ct = default);
    }
}
