using Pure.Primitives.Abstractions.Bool;
using Pure.Primitives.Bool.Operations.Tests.Fakes;

namespace Pure.Primitives.Bool.Operations.Tests;

public sealed record NotTests
{
    [Fact]
    public void ProduceCorrectValueOnTrue()
    {
        IBool value = new Not(new True());
        Assert.False(value.BoolValue);
    }

    [Fact]
    public void ProduceCorrectValueOnFalse()
    {
        IBool value = new Not(new False());
        Assert.True(value.BoolValue);
    }

    [Fact]
    public void ThrowsExceptionOnEquals()
    {
        IBool value = new BoolWithEvaluationMarker(true);
        _ = Assert.Throws<NotSupportedException>(() =>
            new Not(value).Equals(new Not(value))
        );
    }

    [Fact]
    public void ThrowsExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new Not(new True()).Equals(new object())
        );
    }

    [Fact]
    public void ThrowsExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() => new Not(new True()).GetHashCode());
    }

    [Fact]
    public void ThrowsExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() => new Not(new True()).ToString());
    }
}
