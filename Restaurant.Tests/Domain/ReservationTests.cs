using Restaurant.Domain.Entities;
using Restaurant.Domain.Enums;
using Restaurant.Domain.Exceptions;
using Restaurant.Tests.TestHelpers;
using Xunit;

namespace Restaurant.Tests.Domain;

public class ReservationTests
{
    [Fact]
    public void Create_ValidReservation_IsConfirmed()
    {
        var client = TestData.CreateClient();
        var table = TestData.CreateTable();
        var start = TestData.FutureStart;

        var reservation = new Reservation(client, table, start, start.AddHours(2), 3);

        Assert.Equal(client, reservation.Client);
        Assert.Equal(table, reservation.Table);
        Assert.Equal(3, reservation.GuestsCount);
        Assert.Equal(ReservationStatus.Confirmed, reservation.Status);
    }

    [Fact]
    public void Create_WithInvalidData_Throws()
    {
        var start = TestData.FutureStart;

        Assert.Throws<ArgumentNullValueException>(
            () => new Reservation(null!, TestData.CreateTable(), start, start.AddHours(2), 2));
        Assert.Throws<ArgumentNullValueException>(
            () => new Reservation(TestData.CreateClient(), null!, start, start.AddHours(2), 2));
        Assert.Throws<InvalidGuestsCountException>(
            () => new Reservation(TestData.CreateClient(), TestData.CreateTable(), start, start.AddHours(2), 0));
        Assert.Throws<InvalidReservationTimeException>(
            () => new Reservation(TestData.CreateClient(), TestData.CreateTable(), start, start, 2));
    }

    [Fact]
    public void Cancel_WorksAndRejectsSecondCancel()
    {
        var reservation = TestData.CreateReservation();

        reservation.Cancel();

        Assert.Equal(ReservationStatus.Cancelled, reservation.Status);
        Assert.Throws<ReservationAlreadyCancelledException>(() => reservation.Cancel());
    }

    [Fact]
    public void Expire_RespectsGracePeriod()
    {
        var reservation = TestData.CreateReservation();

        Assert.Throws<InvalidReservationStatusException>(
            () => reservation.Expire(reservation.StartTime.AddMinutes(5)));

        reservation.Expire(reservation.StartTime.AddMinutes(15));
        Assert.Equal(ReservationStatus.Expired, reservation.Status);
    }

    [Fact]
    public void Transfer_WorksAndRejectsNotConfirmedReservation()
    {
        var reservation = TestData.CreateReservation();
        var newTable = TestData.CreateTable(id: 2, number: 6, seats: 2);
        var newStart = reservation.StartTime.AddDays(1).Date.AddHours(18);

        reservation.Transfer(newTable, newStart, newStart.AddHours(1), 2);

        Assert.Equal(newTable, reservation.Table);
        Assert.Equal(2, reservation.GuestsCount);

        var cancelled = TestData.CreateReservation();
        cancelled.Cancel();
        Assert.Throws<InvalidReservationStatusException>(
            () => cancelled.Transfer(TestData.CreateTable(), newStart, newStart.AddHours(1), 2));
    }
}
