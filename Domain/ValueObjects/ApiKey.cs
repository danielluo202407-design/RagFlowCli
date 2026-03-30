namespace RagFlowCli.Domain.ValueObjects;

/// <summary>
/// API Key 值对象
/// </summary>
public class ApiKey
{
    public string Value { get; }

    private ApiKey(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("API Key cannot be empty", nameof(value));
        }
        Value = value;
    }

    public static ApiKey Create(string value) => new(value);
    
    public override string ToString() => Value;
    
    public override bool Equals(object? obj)
    {
        if (obj is ApiKey other)
        {
            return Value == other.Value;
        }
        return false;
    }
    
    public override int GetHashCode() => Value.GetHashCode();
}
