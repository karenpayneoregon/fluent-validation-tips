using ValidateBirthDateApp1.Models;

namespace ValidateBirthDateApp1.Classes;

internal class MockedData
{
    public static List<Person> PeopleList() =>
        [
            new Person
            {
                FirstName = "John",
                LastName = "Doe",
                BirthDate = new DateOnly(1985, 3, 15)
            },
            new Person
            {
                FirstName = "Jane",
                LastName = "Smith",
                BirthDate = new DateOnly(1990, 7, 22)
            },
            new Person
            {
                FirstName = "Michael",
                LastName = "Johnson",
                BirthDate = new DateOnly(1878, 11, 5)
            },
            new Person
            {
                FirstName = "David",
                LastName = "Brown",
                BirthDate = new DateOnly(1924, 9, 30)
            }
        ];
}