using PulseTreasury.Domain.Exceptions;
using PulseTreasury.Domain.ValueObjects;

namespace PulseTreasury.Domain.UnitTests;

public sealed class MoneyTests
{
    [Fact]
    public void Constructor_ShouldNormalizeCurrencyAndRoundAmountAwayFromZero()
    {
        var money = new Money(100.455m, "eur");

        Assert.Equal(100.46m, money.Amount);
        Assert.Equal("EUR", money.Currency);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("EU")]
    [InlineData("EURO")]
    public void Constructor_ShouldThrowDomainException_WhenCurrencyCodeIsInvalid(string invalidCurrency)
    {
        Assert.Throws<DomainException>(() => new Money(100m, invalidCurrency));
    }

    [Fact]
    public void RecordsWithSameAmountAndCurrency_ShouldBeEqual()
    {
        var first = new Money(250m, "usd");
        var second = new Money(250m, "USD");

        Assert.Equal(first, second);
        Assert.True(first == second);
    }

    [Fact]
    public void AddAndSubtract_ShouldReturnNewMoneyInstance_WhenCurrenciesMatch()
    {
        var initial = new Money(1000m, "EUR");
        var credit = new Money(250m, "EUR");
        var debit = new Money(400m, "EUR");

        var afterAdd = initial.Add(credit);
        var afterSubtract = afterAdd.Subtract(debit);

        Assert.Equal(1000m, initial.Amount);
        Assert.Equal(1250m, afterAdd.Amount);
        Assert.Equal(850m, afterSubtract.Amount);
    }

    [Fact]
    public void Add_ShouldThrowDomainException_WhenCurrenciesDiffer()
    {
        var eur = new Money(100m, "EUR");
        var usd = new Money(100m, "USD");

        Assert.Throws<DomainException>(() => eur.Add(usd));
    }

    [Fact]
    public void SignHelpers_ShouldReflectAmountSign()
    {
        var zero = new Money(0m, "EUR");
        var positive = new Money(10m, "EUR");
        var negative = new Money(-10m, "EUR");

        Assert.True(zero.IsZero());
        Assert.False(zero.IsPositive());
        Assert.False(zero.IsNegative());

        Assert.True(positive.IsPositive());
        Assert.False(positive.IsZero());

        Assert.True(negative.IsNegative());
        Assert.False(negative.IsZero());
    }

    [Fact]
    public void HasCurrency_ShouldMatchNormalizedCurrencyCode()
    {
        var money = new Money(50m, "eur");

        Assert.True(money.HasCurrency("EUR"));
        Assert.True(money.HasCurrency(" eur "));
        Assert.False(money.HasCurrency("USD"));
    }

    [Fact]
    public void Comparisons_ShouldCompareAmountsWhenCurrenciesMatch()
    {
        var smaller = new Money(100m, "EUR");
        var equal = new Money(100m, "EUR");
        var larger = new Money(200m, "EUR");

        Assert.True(larger.IsGreaterThan(smaller));
        Assert.False(smaller.IsGreaterThan(larger));

        Assert.True(equal.IsGreaterThanOrEqual(smaller));
        Assert.True(larger.IsGreaterThanOrEqual(smaller));

        Assert.True(smaller.IsLessThan(larger));
        Assert.False(larger.IsLessThan(smaller));
    }

    [Fact]
    public void Comparisons_ShouldThrowDomainException_WhenCurrenciesDiffer()
    {
        var eur = new Money(100m, "EUR");
        var usd = new Money(100m, "USD");

        Assert.Throws<DomainException>(() => eur.IsGreaterThan(usd));
        Assert.Throws<DomainException>(() => eur.IsGreaterThanOrEqual(usd));
        Assert.Throws<DomainException>(() => eur.IsLessThan(usd));
    }
}
