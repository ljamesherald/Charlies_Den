using CharliesDen.Domain.Common;

namespace CharliesDen.UnitTests.Domain;

public class SlugTests
{
    [Theory]
    [InlineData("Monte Carlo", "monte-carlo")]
    [InlineData("Bucephalandra 'Brownie Blue'", "bucephalandra-brownie-blue")]
    [InlineData("  Mosses & Liverworts  ", "mosses-liverworts")]
    [InlineData("Rotala 'H'ra' AQ-007", "rotala-h-ra-aq-007")]
    [InlineData("Café Orchidée", "cafe-orchidee")]
    public void From_ProducesLowercaseDashSeparatedSlug(string input, string expected)
    {
        Assert.Equal(expected, Slug.From(input));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void From_RejectsBlankInput(string input)
    {
        Assert.ThrowsAny<ArgumentException>(() => Slug.From(input));
    }
}
