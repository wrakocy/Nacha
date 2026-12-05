using Wrak.Nacha.Validation;

namespace Wrak.Nacha.UnitTests.Validation;

public class RoutingNumber_IsValid
{
    [Theory]
    [InlineData("322271627", true)]
    [InlineData("071000013", true)]
    [InlineData("021000021", true)]
    [InlineData("123456789", false)]
    [InlineData("322271620", false)]
    public void ChecksTheNinthDigit(string routingNumber, bool expected)
    {
        Assert.Equal(expected, RoutingNumber.IsValid(routingNumber));
    }

    [Theory]
    [InlineData("32227162")]
    [InlineData("3222716270")]
    [InlineData("32227162X")]
    [InlineData("")]
    public void ThrowsOnBadInput(string text)
    {
        Assert.Throws<ArgumentException>(() => RoutingNumber.IsValid(text));
    }

    [Fact]
    public void ThrowsOnNull()
    {
        Assert.Throws<ArgumentNullException>(() => RoutingNumber.IsValid(null!));
    }
}
