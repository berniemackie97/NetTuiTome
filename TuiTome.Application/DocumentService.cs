using TuiTome.Application.Ports;
using TuiTome.Domain;

namespace TuiTome.Application
{
    public sealed class DocumentService
    {
        private readonly IDocumentLoader[] _loaders;

        public DocumentService(params IDocumentLoader[] loaders) => _loaders = loaders;

        public Task<Document> LoadAsync(string path, CancellationToken ct = default)
        {
            var loader = _loaders.FirstOrDefault(l => l.CanLoad(path))
                ?? throw new InvalidOperationException($"No loader available for '{path}'.");
            return loader.LoadAsync(path, ct);
        }
    }
}
