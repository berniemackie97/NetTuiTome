
namespace TuiTome.Domain
{
    public readonly record struct DocumentID(Guid Value)
    {
        public static DocumentID New() => new(Guid.NewGuid());
        public override string ToString() => Value.ToString();
    }
}
