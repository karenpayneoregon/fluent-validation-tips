#nullable disable
using FluentValidation;
using ValidateBirthDateApp1.LanguageExtensions;
using ValidateBirthDateApp1.Models;

namespace ValidateBirthDateApp1.Validators;

public class PersonValidator : AbstractValidator<Person>
{
    public PersonValidator()
    {

        Include(new FirstLastNameValidator());
        RuleFor(x => x.BirthDate).BirthDateRule();

    }
}