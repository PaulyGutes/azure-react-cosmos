using FluentValidation;
using Sandbox.Orchestrator.Application.Transport;

namespace Sandbox.Orchestrator.Application.Validation;

public sealed class ValidationDemoRequestValidator : TransportValidatorBase<ValidationDemoRequest>
{
    public ValidationDemoRequestValidator()
    {
        RuleFor(x => x.Message)
            .NotEmpty()
            .WithMessage("Message is required.")
            .MaximumLength(500)
            .WithMessage("Message must not exceed 500 characters.");
    }
}
