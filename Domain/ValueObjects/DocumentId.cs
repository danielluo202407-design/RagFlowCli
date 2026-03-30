namespace RagFlowCli.Domain.ValueObjects;

/// <summary>
/// 文档 ID 值对象
/// </summary>
public class DocumentId
{
    public string Value { get; }

    private DocumentId(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Document ID cannot be empty", nameof(value));
        }
        Value = value;
    }

    public static DocumentId Create(string value) => new(value);
    
    public override string ToString() => Value;
    
    public override bool Equals(object? obj)
    {
        if (obj is DocumentId other)
        {
            return Value == other.Value;
        }
        return false;
    }
    
    public override int GetHashCode() => Value.GetHashCode();
}
