using Spectre.Console;
using ValidateBirthDateApp1.Classes;
using ValidateBirthDateApp1.Classes.Core;
using ValidateBirthDateApp1.Models;
using ValidateBirthDateApp1.Validators;

namespace ValidateBirthDateApp1;

internal partial class Program
{
    static void Main(string[] args)
    {

        SpectreConsoleHelpers.PrintPink();

        var people = MockedData.PeopleList();


        var validator = new PersonValidator();
        
        foreach (var (index, person) in people.Index())
        {
            var result = validator.Validate(person);
            if (!result.IsValid)
            {
                SpectreConsoleHelpers.PrintValidationErrors(index, result.Errors);
            }
            else
            {
                SpectreConsoleHelpers.PrintValidPerson(index, person);
            }

        }

        SpectreConsoleHelpers.ExitPrompt(Justify.Left);
    }
}


