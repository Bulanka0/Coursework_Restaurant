using Restaurant.Domain.Entities;
using Restaurant.Domain.Exceptions;
using Restaurant.Tests.TestHelpers;
using Xunit;

namespace Restaurant.Tests.Domain;

public class TableTests
{
    [Fact]
    public void Create_ValidTable_SetsProperties()
    {
        var table = TestData.CreateTable();

        Assert.Equal(5, table.Number);
        Assert.Equal(4, table.Seats);
        Assert.True(table.IsAvailable);
        Assert.Equal(TimeSpan.FromHours(10), table.BookableFrom);
        Assert.Equal(TimeSpan.FromHours(22), table.BookableTo);
    }

    [Fact]
    public void CreateAndUpdate_WithInvalidData_Throws()
    {
        Assert.Throws<ArgumentNullValueException>(
            () => new Table(1, 0, 4, TimeSpan.FromHours(10), TimeSpan.FromHours(22)));
        Assert.Throws<ArgumentNullValueException>(
            () => new Table(1, 5, 0, TimeSpan.FromHours(10), TimeSpan.FromHours(22)));
        Assert.Throws<InvalidBookingHoursException>(
            () => new Table(1, 5, 4, TimeSpan.FromHours(22), TimeSpan.FromHours(10)));

        var table = TestData.CreateTable();
        Assert.Throws<InvalidBookingHoursException>(
            () => table.UpdateBookingHours(TimeSpan.FromHours(21), TimeSpan.FromHours(9)));
    }

    [Fact]
    public void BookableWindowAndAvailability_Work()
    {
        var table = TestData.CreateTable();
        var day = TestData.FutureStart.Date;

        Assert.True(table.IsBookableFor(day.AddHours(13), day.AddHours(15)));
        Assert.True(table.IsBookableFor(day.AddHours(10), day.AddHours(22)));
        Assert.False(table.IsBookableFor(day.AddHours(9), day.AddHours(12)));
        Assert.False(table.IsBookableFor(day.AddHours(21), day.AddHours(23)));
        Assert.False(table.IsBookableFor(day.AddHours(21), day.AddDays(1).AddHours(1)));

        table.MakeUnavailable();
        Assert.False(table.IsAvailable);
        table.MakeAvailable();
        Assert.True(table.IsAvailable);
    }
}
