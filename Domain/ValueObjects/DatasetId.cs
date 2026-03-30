namespace RagFlowCli.Domain.ValueObjects;

/// <summary>
/// 数据集 ID 值对象
/// </summary>
public class DatasetId
{
    public string Value { get; }

    private DatasetId(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Dataset ID cannot be empty", nameof(value));
        }
        Value = value;
    }

    public static DatasetId Create(string value) => new(value);
    
    public override string ToString() => Value;
    
    public override bool Equals(object? obj)
    {
        if (obj is DatasetId other)
        {
            return Value == other.Value;
        }
        return false;
    }
    
    public override int GetHashCode() => Value.GetHashCode();
}
