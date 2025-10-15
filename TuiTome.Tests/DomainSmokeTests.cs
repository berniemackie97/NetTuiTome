using FluentAssertions;
using TuiTome.Domain;

namespace TuiTome.Tests
{
    public class DomainSmokeTests
    {
        [Fact]
        public void TextSpan_validates_and_behaves()
        {
            Action negStart = () => new TextSpan(-1, 5);
            Action negLen = () => new TextSpan(0, -1);
            negStart.Should().Throw<ArgumentOutOfRangeException>();
            negLen.Should().Throw<ArgumentOutOfRangeException>();

            var s = new TextSpan(10, 5);
            s.End.Should().Be(15);
            s.Contains(12).Should().BeTrue();
            s.Contains(15).Should().BeFalse(); // half-open
        }

        [Fact]
        public void Note_requires_content_and_values_equal()
        {
            var id = DocumentID.New();
            var span = new TextSpan(0, 0);

            Action empty = () => new Note(id, span, DateTimeOffset.UtcNow, "");
            empty.Should().Throw<ArgumentException>();

            var a = new Highlight(id, new TextSpan(1, 3), DateTimeOffset.UnixEpoch, "#ffff00");
            var b = new Highlight(id, new TextSpan(1, 3), DateTimeOffset.UnixEpoch, "#ffff00");
            a.Should().Be(b);
        }
    }
}