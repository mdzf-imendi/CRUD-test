using FluentValidation;
using WinningProductsHub.Application.DTOs.Products;

namespace WinningProductsHub.Application.Validators;

public class CreateProductRequestValidator : AbstractValidator<CreateProductRequest>
{
    public CreateProductRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required")
            .MaximumLength(200).WithMessage("Title must not exceed 200 characters");
        
        RuleFor(x => x.Description)
            .MaximumLength(5000).WithMessage("Description must not exceed 5000 characters");
        
        RuleFor(x => x.Category)
            .NotEmpty().WithMessage("Category is required")
            .MaximumLength(100).WithMessage("Category must not exceed 100 characters");
        
        RuleFor(x => x.Platform)
            .MaximumLength(50).WithMessage("Platform must not exceed 50 characters");
        
        RuleFor(x => x.ScoreDemand)
            .InclusiveBetween(1, 100).WithMessage("Demand score must be between 1 and 100");
        
        RuleFor(x => x.ScoreCompetition)
            .InclusiveBetween(1, 100).WithMessage("Competition score must be between 1 and 100");
        
        RuleFor(x => x.ScoreMargin)
            .InclusiveBetween(1, 100).WithMessage("Margin score must be between 1 and 100");
        
        RuleFor(x => x.PriceMin)
            .GreaterThanOrEqualTo(0).When(x => x.PriceMin.HasValue)
            .WithMessage("Minimum price must be non-negative");
        
        RuleFor(x => x.PriceMax)
            .GreaterThanOrEqualTo(x => x.PriceMin ?? 0).When(x => x.PriceMax.HasValue && x.PriceMin.HasValue)
            .WithMessage("Maximum price must be greater than or equal to minimum price");
        
        RuleFor(x => x.SupplierUrl)
            .MaximumLength(2000).WithMessage("Supplier URL must not exceed 2000 characters");
        
        RuleFor(x => x.SourceUrl)
            .MaximumLength(2000).WithMessage("Source URL must not exceed 2000 characters");
        
        RuleForEach(x => x.Images).SetValidator(new CreateProductImageRequestValidator());
    }
}

public class CreateProductImageRequestValidator : AbstractValidator<CreateProductImageRequest>
{
    public CreateProductImageRequestValidator()
    {
        RuleFor(x => x.Url)
            .NotEmpty().WithMessage("Image URL is required")
            .MaximumLength(2000).WithMessage("Image URL must not exceed 2000 characters");
        
        RuleFor(x => x.AltText)
            .MaximumLength(500).WithMessage("Alt text must not exceed 500 characters");
    }
}

public class UpdateProductRequestValidator : AbstractValidator<UpdateProductRequest>
{
    public UpdateProductRequestValidator()
    {
        RuleFor(x => x.Title)
            .MaximumLength(200).WithMessage("Title must not exceed 200 characters")
            .When(x => x.Title != null);
        
        RuleFor(x => x.Description)
            .MaximumLength(5000).WithMessage("Description must not exceed 5000 characters")
            .When(x => x.Description != null);
        
        RuleFor(x => x.Category)
            .MaximumLength(100).WithMessage("Category must not exceed 100 characters")
            .When(x => x.Category != null);
        
        RuleFor(x => x.ScoreDemand)
            .InclusiveBetween(1, 100).WithMessage("Demand score must be between 1 and 100")
            .When(x => x.ScoreDemand.HasValue);
        
        RuleFor(x => x.ScoreCompetition)
            .InclusiveBetween(1, 100).WithMessage("Competition score must be between 1 and 100")
            .When(x => x.ScoreCompetition.HasValue);
        
        RuleFor(x => x.ScoreMargin)
            .InclusiveBetween(1, 100).WithMessage("Margin score must be between 1 and 100")
            .When(x => x.ScoreMargin.HasValue);
        
        RuleForEach(x => x.Images).SetValidator(new CreateProductImageRequestValidator());
    }
}

public class UpdateProductNoteRequestValidator : AbstractValidator<UpdateProductNoteRequest>
{
    public UpdateProductNoteRequestValidator()
    {
        RuleFor(x => x.Note)
            .NotEmpty().WithMessage("Note is required")
            .MaximumLength(10000).WithMessage("Note must not exceed 10000 characters");
    }
}
