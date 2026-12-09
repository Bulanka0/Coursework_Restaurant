using Restaurant.ValueObjects;
using Restaurant.ValueObjects.Exceptions;
using Xunit;

namespace Restaurant.Tests.ValueObjects;

public class PhoneTests
{
    [Fact]
    public void Phone_ValidAndInvalidValues_Work()
    {
        var phone = new Phone("+79001234567");

        Assert.Equal("+79001234567", phone.Value);
        Assert.Equal(phone, new Phone("+79001234567"));

        Assert.Throws<ArgumentNullOrWhiteSpaceException>(() => new Phone(""));
        Assert.Throws<InvalidPhoneException>(() => new Phone("123"));
    }
}
