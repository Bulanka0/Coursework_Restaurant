using Restaurant.Domain.Entities;
using Restaurant.Domain.Exceptions;
using Restaurant.Tests.TestHelpers;
using Restaurant.ValueObjects;
using Xunit;

namespace Restaurant.Tests.Domain;

public class ClientTests
{
    [Fact]
    public void CreateAndChangeData_WorksAndRejectsNull()
    {
        var client = TestData.CreateClient();

        client.ChangeName(new PersonName("Анна Петрова"));
        client.ChangePhone(new Phone("+79007654321"));

        Assert.Equal("Анна Петрова", client.Name.Value);
        Assert.Equal("+79007654321", client.Phone.Value);
        Assert.Empty(client.Reservations);

        Assert.Throws<ArgumentNullValueException>(
            () => new Client(null!, new Phone(TestData.ClientPhone)));
        Assert.Throws<ArgumentNullValueException>(() => client.ChangeName(null!));
        Assert.Throws<ArgumentNullValueException>(() => client.ChangePhone(null!));
    }
}
