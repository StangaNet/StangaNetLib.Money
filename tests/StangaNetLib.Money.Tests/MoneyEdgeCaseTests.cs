using System.Globalization;
using MoneyVo = StangaNetLib.Money.ValueObjects.Money;

namespace StangaNetLib.Money.Tests;

public class MoneyEdgeCaseTests
{
    private static MoneyVo Eur(long cents) => MoneyVo.FromMinorUnits(cents).Value!;

    [Theory]
    [InlineData("eur", "EUR")]
    [InlineData(" usd ", "USD")]
    [InlineData("Gbp", "GBP")]
    public void FromMinorUnits_ShouldNormalizeCurrencyCode(string input, string expected)
    {
        var result = MoneyVo.FromMinorUnits(100, input);

        result.IsSuccess.Should().BeTrue();
        result.Value!.CurrencyCode.Should().Be(expected);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("EU")]
    [InlineData("EURO")]
    [InlineData("E1R")]
    [InlineData("€€€")]
    public void FromDecimal_InvalidCurrency_ShouldFailWithCurrencyError(string currency)
    {
        var result = MoneyVo.FromDecimal(1m, currency);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Validation.Currency");
    }

    [Theory]
    [InlineData("-12.34", -1234L)]
    [InlineData("0.01", 1L)]
    [InlineData("0.1", 10L)]
    [InlineData("1000000", 100000000L)]
    public void FromDecimal_ShouldHandleSignAndScale(string amount, long expected)
    {
        // Decimal literals cannot be attribute arguments; parse exact text instead of casting from double,
        // whose conversion to decimal differs across runtimes (0.1d -> 0.10000000000000001m on .NET 11).
        var result = MoneyVo.FromDecimal(decimal.Parse(amount, System.Globalization.CultureInfo.InvariantCulture));

        result.IsSuccess.Should().BeTrue();
        result.Value!.MinorUnits.Should().Be(expected);
    }

    [Fact]
    public void FromDecimal_TrailingZerosBeyondTwoDigits_ShouldBeAccepted()
    {
        var result = MoneyVo.FromDecimal(12.3400m);

        result.IsSuccess.Should().BeTrue();
        result.Value!.MinorUnits.Should().Be(1234);
    }

    [Fact]
    public void FromDecimal_Overflow_ShouldFail()
    {
        var result = MoneyVo.FromDecimal(100_000_000_000_000_000_000m);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Validation.Amount");
    }

    [Theory]
    [InlineData("  12,34  ", 1234L)]
    [InlineData("-5,50", -550L)]
    [InlineData("1.000.000,00", 100000000L)]
    [InlineData("7", 700L)]
    public void Parse_ShouldTrimAndHandleSignAndThousands(string input, long expected)
    {
        var result = MoneyVo.Parse(input);

        result.IsSuccess.Should().BeTrue();
        result.Value!.MinorUnits.Should().Be(expected);
    }

    [Fact]
    public void Parse_WithExplicitCurrency_ShouldUseIt()
    {
        var result = MoneyVo.Parse("3.50", "usd");

        result.IsSuccess.Should().BeTrue();
        result.Value!.CurrencyCode.Should().Be("USD");
        result.Value.MinorUnits.Should().Be(350);
    }

    [Fact]
    public void Parse_WithInvalidCurrency_ShouldFail()
    {
        MoneyVo.Parse("3.50", "XX").IsFailure.Should().BeTrue();
    }

    [Fact]
    public void Parse_TooManyFractionalDigits_ShouldFail()
    {
        var result = MoneyVo.Parse("1,234");

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Validation.Amount");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Parse_NullOrWhiteSpace_ShouldThrow(string? input)
    {
        var act = () => MoneyVo.Parse(input!);

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Subtract_CrossCurrency_ShouldFail()
    {
        var eur = Eur(100);
        var usd = MoneyVo.FromMinorUnits(100, "USD").Value!;

        var result = eur.Subtract(usd);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Validation.Currency");
    }

    [Fact]
    public void Subtract_CanGoNegative()
    {
        var result = Eur(100).Subtract(Eur(250));

        result.IsSuccess.Should().BeTrue();
        result.Value!.MinorUnits.Should().Be(-150);
    }

    [Fact]
    public void Subtract_Overflow_ShouldFail()
    {
        var result = Eur(long.MinValue).Subtract(Eur(1));

        result.IsFailure.Should().BeTrue();
    }

    [Fact]
    public void Add_Null_ShouldThrow()
    {
        var act = () => Eur(1).Add(null!);

        act.Should().Throw<ArgumentException>();
    }

    [Theory]
    [InlineData(0, 0L)]
    [InlineData(-1, -1000L)]
    [InlineData(0.5, 500L)]
    [InlineData(0.0005, 1L)]
    [InlineData(0.0004, 0L)]
    public void Multiply_ShouldScaleAndRound(double factor, long expected)
    {
        var result = Eur(1000).Multiply((decimal)factor);

        result.IsSuccess.Should().BeTrue();
        result.Value!.MinorUnits.Should().Be(expected);
        result.Value.CurrencyCode.Should().Be("EUR");
    }

    [Fact]
    public void Multiply_Overflow_ShouldFail()
    {
        Eur(long.MaxValue).Multiply(2m).IsFailure.Should().BeTrue();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    public void Allocate_NonPositiveParts_ShouldFail(int parts)
    {
        var result = Eur(100).Allocate(parts);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Validation.Parts");
    }

    [Fact]
    public void Allocate_ThreeWays_ShouldDistributeRemainderToFirstParts()
    {
        var parts = Eur(100).Allocate(3).Value!;

        parts.Select(p => p.MinorUnits).Should().Equal(34, 33, 33);
    }

    [Fact]
    public void Allocate_NegativeAmount_ShouldPreserveTotal()
    {
        var parts = Eur(-100).Allocate(3).Value!;

        parts.Sum(p => p.MinorUnits).Should().Be(-100);
        parts.Select(p => p.MinorUnits).Should().Equal(-34, -33, -33);
    }

    [Fact]
    public void Allocate_ZeroRatio_ShouldReceiveNothing()
    {
        var parts = Eur(101).Allocate(new[] { 1, 0, 1 }).Value!;

        parts[1].MinorUnits.Should().Be(0);
        parts.Sum(p => p.MinorUnits).Should().Be(101);
    }

    [Theory]
    [InlineData(new int[0])]
    [InlineData(new[] { 0, 0 })]
    [InlineData(new[] { 1, -1 })]
    public void Allocate_InvalidRatios_ShouldFail(int[] ratios)
    {
        var result = Eur(100).Allocate(ratios);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Validation.Ratios");
    }

    [Fact]
    public void Allocate_ShouldKeepCurrency()
    {
        var usd = MoneyVo.FromMinorUnits(10, "USD").Value!;

        usd.Allocate(4).Value!.Should().OnlyContain(m => m.CurrencyCode == "USD");
    }

    [Fact]
    public void Equality_DifferentCurrency_ShouldNotBeEqual()
    {
        var eur = Eur(100);
        var usd = MoneyVo.FromMinorUnits(100, "USD").Value!;

        eur.Should().NotBe(usd);
    }

    [Fact]
    public void CompareTo_Null_ShouldBePositive()
    {
        Eur(0).CompareTo(null).Should().BePositive();
    }

    [Fact]
    public void CompareTo_CrossCurrency_ShouldThrow()
    {
        var act = () => Eur(1).CompareTo(MoneyVo.FromMinorUnits(1, "USD").Value!);

        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void ComparisonOperators_ShouldMatchMinorUnits()
    {
        var small = Eur(1);
        var big = Eur(2);

        (small < big).Should().BeTrue();
        (big > small).Should().BeTrue();
        (small <= Eur(1)).Should().BeTrue();
        (big >= Eur(2)).Should().BeTrue();
        (big < small).Should().BeFalse();
    }

    [Fact]
    public void Format_WithInvariantCulture_ShouldUseInvariantPattern()
    {
        var formatted = Eur(123456).Format(CultureInfo.InvariantCulture);

        formatted.Should().Contain("1,234.56");
    }

    [Fact]
    public void ToString_ShouldEqualDefaultFormat()
    {
        var money = Eur(1234);

        money.ToString().Should().Be(money.Format());
    }
}
