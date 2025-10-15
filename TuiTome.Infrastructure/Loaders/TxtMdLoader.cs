using TuiTome.Application.Ports;
using TuiTome.Domain;

namespace TuiTome.Infrastructure.Loaders
{
    public sealed class TxtMdLoader : IDocumentLoader
    {
        public bool CanLoad(string path)
        {
            var ext = Path.GetExtension(path).ToLowerInvariant();
            return ext is ".txt" or ".md" or ".markdown";
        }

        public async Task<Document> LoadAsync(string path, CancellationToken ct = default)
        {
            if (!File.Exists(path)) throw new FileNotFoundException("File not found", path);
            var ext = Path.GetExtension(path).ToLowerInvariant();
            var mime = ext switch
            {
                ".txt" => "text/plain",
                ".md" or ".markdown" => "text/markdown",
                _ => "application/octet-stream"
            };

            using var sr = new StreamReader(path);
            var content = await sr.ReadToEndAsync();
            ct.ThrowIfCancellationRequested();

            return new Document(DocumentID.New(), path, mime, content);
        }
    }
}
