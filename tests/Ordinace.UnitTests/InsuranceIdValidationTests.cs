using Ordinace.Application.Validators;
using Xunit;

namespace Ordinace.UnitTests;

public class InsuranceIdValidationTests
{
    [Theory]
    // Valid Czech Rodná čísla (7504181234: 750418123 % 11 = 4)
    [InlineData("7504181234", true)]
    [InlineData("750418/1234", true)] // with slash
    [InlineData(" 750418 / 1234 ", true)] // with spaces
    // Invalid
    [InlineData("123", false)] // too short
    [InlineData("abcdefghij", false)] // not numbers
    [InlineData("7504181239", false)] // invalid modulo 11 check digit (expected 4)
    public void IsValid_ValidatesCzechInsuranceId(string rawInput, bool expectedValid)
    {
        var isValid = InsuranceIdValidator.IsValid(rawInput);
        Assert.Equal(expectedValid, isValid);
    }

    [Theory]
    [InlineData("750418/1234", "7504181234")]
    [InlineData(" 800101 / 9999 ", "8001019999")]
    [InlineData("", "")]
    public void Normalize_StripsNonDigits(string input, string expected)
    {
        var actual = InsuranceIdValidator.Normalize(input);
        Assert.Equal(expected, actual);
    }
}
