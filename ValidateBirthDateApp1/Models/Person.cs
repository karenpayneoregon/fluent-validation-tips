using ValidateBirthDateApp1.Interfaces;

namespace ValidateBirthDateApp1.Models;

public class Person : IPerson
{
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public DateOnly BirthDate { get; set; }
}
