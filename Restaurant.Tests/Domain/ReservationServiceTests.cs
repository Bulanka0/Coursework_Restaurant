using Restaurant.Domain.Enums;
using Restaurant.Domain.Exceptions;
using Restaurant.Domain.Services;
using Restaurant.Tests.TestHelpers;
using Xunit;

namespace Restaurant.Tests.Domain;

public class ReservationServiceTests
{
    private readonly ReservationService _service = new();

    [Fact]
    public void CreateReservation_WithValidAndInvalidData_Works()
    {
        var reservation = _service.CreateReservation(
            TestData.CreateClient(),
            TestData.CreateTable(),
            TestData.FutureStart,
            TestData.FutureStart.AddHours(2),
            3);

        Assert.Equal(ReservationStatus.Confirmed, reservation.Status);

        Assert.Throws<ArgumentNullValueException>(
            () => _service.CreateReservation(null!, TestData.CreateTable(), TestData.FutureStart, TestData.FutureStart.AddHours(2), 2));
        Assert.Throws<TableSeatsExceededException>(
            () => _service.CreateReservation(TestData.CreateClient(), TestData.CreateTable(seats: 2), TestData.FutureStart, TestData.FutureStart.AddHours(2), 3));
    }

    [Fact]
    public void CreateReservation_OutsideTableWindow_Throws()
    {
        var start = TestData.FutureStart.Date.AddHours(23);

        Assert.Throws<ReservationOutsideTableBookingHoursException>(
            () => _service.CreateReservation(
                TestData.CreateClient(),
                TestData.CreateTable(),
                start,
                start.AddHours(1),
                2));
    }

    [Fact]
    public void TransferAndExpire_Work()
    {
        var reservation = TestData.CreateReservation();
        var newTable = TestData.CreateTable(id: 2, number: 6, seats: 2);
        var newStart = reservation.StartTime.Date.AddHours(18);

        _service.TransferReservation(reservation, newTable, newStart, newStart.AddHours(1), 2);
        Assert.Equal(newTable, reservation.Table);

        Assert.Throws<InvalidReservationStatusException>(
            () => _service.ExpireNoShowReservation(reservation, newStart.AddMinutes(5)));

        _service.ExpireNoShowReservation(reservation, newStart.AddMinutes(15));
        Assert.Equal(ReservationStatus.Expired, reservation.Status);
    }
}
