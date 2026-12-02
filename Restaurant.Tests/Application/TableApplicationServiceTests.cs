using AutoMapper;
using Moq;
using Restaurant.Application.Services;
using Restaurant.Domain.Entities;
using Restaurant.Domain.Repositories.Abstractions;
using Restaurant.Tests.TestHelpers;
using Xunit;

namespace Restaurant.Tests.Application;

public class TableApplicationServiceTests
{
    private readonly Mock<ITableRepository> _tableRepository = new();
    private readonly Mock<IReservationRepository> _reservationRepository = new();
    private readonly IMapper _mapper = MapperFactory.Create();

    private TableApplicationService CreateService()
        => new(_tableRepository.Object, _reservationRepository.Object, _mapper);

    [Fact]
    public async Task GetModelsByIdAndInvalidRequest_Work()
    {
        var table = TestData.CreateTable();
        _tableRepository
            .Setup(repository => repository.GetAllAsync(It.IsAny<CancellationToken>(), true))
            .ReturnsAsync([table]);
        _tableRepository
            .Setup(repository => repository.GetByIdAsync(table.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(table);

        var models = await CreateService().GetModelsAsync();
        var model = await CreateService().GetModelByIdAsync(table.Id);
        var invalid = await CreateService().GetAvailableModelsAsync(
            TestData.FutureStart,
            TestData.FutureStart.AddHours(1),
            guestsCount: 0);

        Assert.Single(models);
        Assert.NotNull(model);
        Assert.Empty(invalid);
    }

    [Fact]
    public async Task GetAvailable_FiltersBySeatsWindowAndReservations()
    {
        var start = TestData.FutureStart.Date.AddHours(13);
        var end = start.AddHours(2);
        var table1 = TestData.CreateTable(id: 1, number: 1, seats: 4);
        var table2 = TestData.CreateTable(id: 2, number: 2, seats: 2);
        var table3 = TestData.CreateTable(
            id: 3,
            number: 3,
            seats: 4,
            bookableFrom: TimeSpan.FromHours(12),
            bookableTo: TimeSpan.FromHours(20));

        var busyReservation = TestData.CreateReservation(table: table1, start: start);
        var cancelledReservation = TestData.CreateReservation(table: table3, start: start);
        cancelledReservation.Cancel();

        _tableRepository
            .Setup(repository => repository.GetAvailableTablesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync([table1, table2, table3]);
        _reservationRepository
            .Setup(repository => repository.GetByDateAsync(start.Date, It.IsAny<CancellationToken>()))
            .ReturnsAsync([busyReservation, cancelledReservation]);

        var models = await CreateService().GetAvailableModelsAsync(start, end, guestsCount: 3);

        var model = Assert.Single(models);
        Assert.Equal(table3.Id, model.Id);
    }
}
