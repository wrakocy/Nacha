using Wrak.Nacha.Validation;

namespace Wrak.Nacha.UnitTests.Validation;

public class RoutingNumber_ComputeCheckDigit
{
    [Theory]
    [InlineData("06550334", 8)]
    [InlineData("12400154", 5)]
    [InlineData("26557758", 5)]
    [InlineData("02100002", 1)]
    [InlineData("01100001", 5)]
    [InlineData("02600959", 3)]
    [InlineData("12345678", 0)]
    [InlineData("00000000", 0)]
    public void ComputesTheDigit(string eightDigits, int expected)
    {
        Assert.Equal(expected, RoutingNumber.ComputeCheckDigit(eightDigits));
    }

    [Theory]
    [InlineData("1234567")]
    [InlineData("123456789")]
    [InlineData("1234567A")]
    [InlineData("")]
    [InlineData("        ")]
    public void ThrowsOnBadInput(string text)
    {
        Assert.Throws<ArgumentException>(() => RoutingNumber.ComputeCheckDigit(text));
    }

    [Fact]
    public void ThrowsOnNull()
    {
        Assert.Throws<ArgumentNullException>(() => RoutingNumber.ComputeCheckDigit(null!));
    }
}
