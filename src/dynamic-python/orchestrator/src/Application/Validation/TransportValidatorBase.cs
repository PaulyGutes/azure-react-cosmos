using FluentValidation;

namespace Sandbox.Orchestrator.Application.Validation;

public abstract class TransportValidatorBase<T> : AbstractValidator<T>
{
    protected TransportValidatorBase()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;
    }
}
