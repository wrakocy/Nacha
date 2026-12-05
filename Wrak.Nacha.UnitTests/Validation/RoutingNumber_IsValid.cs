using Wrak.Nacha.Validation;

namespace Wrak.Nacha.UnitTests.Validation;

public class RoutingNumber_IsValid
{
    [Theory]
    [InlineData("065503681", true)]
    [InlineData("124001545", true)]
    [InlineData("021000021", true)]
    [InlineData("123456789", false)]
    [InlineData("065503680", false)]
    public void ChecksTheNinthDigit(string routingNumber, bool expected)
    {
        Assert.Equal(expected, RoutingNumber.IsValid(routingNumber));
    }

    [Theory]
    [InlineData("06550368")]
    [InlineData("0655036810")]
    [InlineData("06550368X")]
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
