using Pure.Primitives.Abstractions.Bool;

namespace Pure.Primitives.Bool.Operations;

public sealed record Not : IBool
{
    private readonly IBool _value;

    public Not(IBool boolValue)
    {
        _value = boolValue;
    }

    public bool BoolValue => !_value.BoolValue;

    public bool Equals(Not? other)
    {
        throw new NotSupportedException();
    }

    public override int GetHashCode()
    {
        throw new NotSupportedException();
    }

    public override string ToString()
    {
        throw new NotSupportedException();
    }
}
