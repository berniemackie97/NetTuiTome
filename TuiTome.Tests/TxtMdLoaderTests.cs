using FluentAssertions;
using TuiTome.Infrastructure.Loaders;

namespace TuiTome.Tests
{
    public class TxtMdLoaderTests
    {
        [Fact]
        public async Task Loads_txt_file()
        {
            var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".txt");
            try
            {
                File.WriteAllText(path, "hello");
                var loader = new TxtMdLoader();

                loader.CanLoad(path).Should().BeTrue();

                var doc = await loader.LoadAsync(path);
                doc.Mime.Should().Be("text/plain");
                doc.Content.Should().Be("hello");
            }
            finally
            {
                if (File.Exists(path)) File.Delete(path);
            }
        }
    }
}
