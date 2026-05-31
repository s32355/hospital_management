using FluentValidation;
using hospital_management.DTOs;

namespace hospital_management.Validations;

public class BedAssignmentPayloadValidator : AbstractValidator<BedAssignmentPayload>
{
    public  BedAssignmentPayloadValidator()
    {
        RuleFor(x => x.From)
            .NotEmpty().WithMessage("From field is required");
        
        RuleFor(x => x.To)
            .GreaterThan(x => x.From)
            .When(x => x.To.HasValue)
            .WithMessage("'to' must be later than 'from'.");

        RuleFor(x => x.BedType)
            .NotEmpty().WithMessage("BedType field is required");
        
        RuleFor(x => x.Ward)
            .NotEmpty().WithMessage("Ward field is required");
    }
}