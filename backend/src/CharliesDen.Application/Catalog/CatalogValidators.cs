using CharliesDen.Domain.Catalog;
using FluentValidation;

namespace CharliesDen.Application.Catalog;

public sealed class CreatePlantRequestValidator : AbstractValidator<CreatePlantRequest>
{
    public CreatePlantRequestValidator()
    {
        RuleFor(x => x.Sku)
            .NotEmpty()
            .MaximumLength(Plant.SkuMaxLength)
            .Matches("^[A-Za-z0-9-]+$").WithMessage("SKU may contain only letters, numbers and dashes.");

        RuleFor(x => x.CommonName).NotEmpty().MaximumLength(Plant.NameMaxLength);
        RuleFor(x => x.ScientificName).MaximumLength(Plant.NameMaxLength);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(Plant.DescriptionMaxLength);
        RuleFor(x => x.CategorySlug).NotEmpty();

        RuleFor(x => x.Price)
            .GreaterThan(0)
            .LessThanOrEqualTo(10_000)
            .PrecisionScale(10, 2, ignoreTrailingZeros: true);

        RuleFor(x => x.StockQuantity).GreaterThanOrEqualTo(0);

        RuleFor(x => x.Format).IsInEnum();
        RuleFor(x => x.CareLevel).IsInEnum();
        RuleFor(x => x.Light).IsInEnum();

        RuleFor(x => x.Environments)
            .NotEmpty().WithMessage("Choose at least one environment.");
        RuleForEach(x => x.Environments)
            .IsInEnum()
            .NotEqual(PlantEnvironment.None);

        RuleFor(x => x.ImageUrl)
            .Must(url => Uri.TryCreate(url, UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps)
            .When(x => !string.IsNullOrWhiteSpace(x.ImageUrl))
            .WithMessage("Image URL must be an absolute https:// URL.");
    }
}

public sealed class PlantQueryValidator : AbstractValidator<PlantQuery>
{
    public PlantQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize).InclusiveBetween(1, PlantQuery.MaxPageSize);
        RuleFor(x => x.Search).MaximumLength(100);
        RuleFor(x => x.MinPrice).GreaterThanOrEqualTo(0).When(x => x.MinPrice.HasValue);
        RuleFor(x => x.MaxPrice)
            .GreaterThanOrEqualTo(x => x.MinPrice!.Value)
            .When(x => x.MinPrice.HasValue && x.MaxPrice.HasValue)
            .WithMessage("Max price must be greater than or equal to min price.");
        RuleFor(x => x.Sort).IsInEnum();
    }
}
