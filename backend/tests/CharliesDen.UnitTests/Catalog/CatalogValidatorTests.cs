using CharliesDen.Application.Catalog;
using CharliesDen.Domain.Catalog;

namespace CharliesDen.UnitTests.Catalog;

public class CreatePlantRequestValidatorTests
{
    private readonly CreatePlantRequestValidator _validator = new();

    private static CreatePlantRequest ValidRequest() => new()
    {
        Sku = "AQ-200",
        CommonName = "Staurogyne repens",
        Description = "Compact foreground stem plant.",
        CategorySlug = "aquatic-plants",
        Price = 9.49m,
        StockQuantity = 10,
        Format = PlantFormat.TissueCultureCup,
        CareLevel = CareLevel.Easy,
        Light = LightLevel.Medium,
        Environments = [PlantEnvironment.Aquarium],
    };

    [Fact]
    public void ValidRequest_Passes()
    {
        var result = _validator.Validate(ValidRequest());

        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Theory]
    [InlineData("")]
    [InlineData("has spaces")]
    [InlineData("bad!chars")]
    public void Sku_MustBeLettersNumbersAndDashes(string sku)
    {
        var result = _validator.Validate(ValidRequest() with { Sku = sku });

        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreatePlantRequest.Sku));
    }

    [Fact]
    public void Price_CannotHaveMoreThanTwoDecimals()
    {
        var result = _validator.Validate(ValidRequest() with { Price = 9.999m });

        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreatePlantRequest.Price));
    }

    [Fact]
    public void Environments_MustNotBeEmpty()
    {
        var result = _validator.Validate(ValidRequest() with { Environments = [] });

        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreatePlantRequest.Environments));
    }

    [Theory]
    [InlineData("not a url")]
    [InlineData("http://insecure.example.com/plant.jpg")]
    public void ImageUrl_MustBeHttps(string url)
    {
        var result = _validator.Validate(ValidRequest() with { ImageUrl = url });

        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreatePlantRequest.ImageUrl));
    }
}

public class PlantQueryValidatorTests
{
    private readonly PlantQueryValidator _validator = new();

    [Fact]
    public void DefaultQuery_IsValid()
    {
        Assert.True(_validator.Validate(new PlantQuery()).IsValid);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(PlantQuery.MaxPageSize + 1)]
    public void PageSize_MustBeWithinLimits(int pageSize)
    {
        var result = _validator.Validate(new PlantQuery { PageSize = pageSize });

        Assert.Contains(result.Errors, e => e.PropertyName == nameof(PlantQuery.PageSize));
    }

    [Fact]
    public void MaxPrice_CannotBeBelowMinPrice()
    {
        var result = _validator.Validate(new PlantQuery { MinPrice = 20, MaxPrice = 10 });

        Assert.Contains(result.Errors, e => e.PropertyName == nameof(PlantQuery.MaxPrice));
    }
}
