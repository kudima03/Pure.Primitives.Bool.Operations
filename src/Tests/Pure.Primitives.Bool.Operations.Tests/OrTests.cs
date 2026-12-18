using Pure.Primitives.Abstractions.Bool;
using Pure.Primitives.Bool.Operations.Tests.Fakes;

namespace Pure.Primitives.Bool.Operations.Tests;

public sealed record OrTests
{
    [Fact]
    public void NotEvaluateAfterFirstTrue()
    {
        IReadOnlyCollection<BoolWithEvaluationMarker> values =
        [
            .. Enumerable
                .Range(0, 10)
                .Select(_ => new BoolWithEvaluationMarker(false))
                .Prepend(new BoolWithEvaluationMarker(true)),
        ];
        IBool or = new Or(values);
        _ = or.BoolValue;
        Assert.True(values.Skip(1).All(x => !x.Evaluated));
    }

    [Fact]
    public void ProduceCorrectValueOnAllTrue()
    {
        IBool or = new Or(new True(), new True(), new True(), new True());
        Assert.True(or.BoolValue);
    }

    [Fact]
    public void ProduceCorrectValueOnAllFalse()
    {
        IBool or = new Or(new False(), new False(), new False(), new False());
        Assert.False(or.BoolValue);
    }

    [Fact]
    public void ProduceCorrectValueOnAllTrueOneFalse()
    {
        IBool or = new Or(new True(), new True(), new True(), new False());
        Assert.True(or.BoolValue);
    }

    [Fact]
    public void ProduceCorrectValueOnAllFalseOneTrue()
    {
        IBool or = new Or(new True(), new False(), new False(), new False());
        Assert.True(or.BoolValue);
    }

    [Fact]
    public void ThrowsExceptionOnEmptyArguments()
    {
        IBool or = new Or();
        _ = Assert.Throws<ArgumentException>(() => or.BoolValue);
    }

    [Fact]
    public void ThrowsExceptionOnEquals()
    {
        _ = Assert.Throws<NotSupportedException>(() => new Or().Equals(new Or()));
    }

    [Fact]
    public void ThrowsExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() => new Or().Equals(new object()));
    }

    [Fact]
    public void ThrowsExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() => new Or().GetHashCode());
    }

    [Fact]
    public void ThrowsExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() => new Or().ToString());
    }
}
