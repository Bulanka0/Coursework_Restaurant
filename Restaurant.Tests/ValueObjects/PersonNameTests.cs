using Restaurant.ValueObjects;
using Restaurant.ValueObjects.Exceptions;
using Xunit;

namespace Restaurant.Tests.ValueObjects;

public class PersonNameTests
{
    [Fact]
    public void PersonName_ValidAndInvalidValues_Work()
    {
        var name = new PersonName("Юлия Иванова");

        Assert.Equal("Юлия Иванова", name.Value);
        Assert.Equal(name, new PersonName("Юлия Иванова"));

        Assert.Throws<ArgumentNullOrWhiteSpaceException>(() => new PersonName(null!));
        Assert.Throws<PersonNameTooShortException>(() => new PersonName("А"));
        Assert.Throws<PersonNameTooLongException>(() => new PersonName(new string('А', 101)));
    }
}
