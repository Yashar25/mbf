namespace Scratch_Catch.Application.MainDomain.Profiles.Commands.Validators;
public class UpsertProfileCommandValidator : AbstractValidator<UpsertProfileCommand> {
    public UpsertProfileCommandValidator () {
        RuleFor(p => p.Email).NotEmpty();
    }
}
