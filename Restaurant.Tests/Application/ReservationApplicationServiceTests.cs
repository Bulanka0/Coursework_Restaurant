using AutoMapper;
using Moq;
using Restaurant.Application.Services;
using Restaurant.Domain.Entities;
using Restaurant.Domain.Enums;
using Restaurant.Domain.Exceptions;
using Restaurant.Domain.Repositories.Abstractions;
using Restaurant.Domain.Services;
using Restaurant.Tests.TestHelpers;
using Xunit;

namespace Restaurant.Tests.Application;

public class ReservationApplicationServiceTests
{
    private readonly Mock<IReservationRepository> _reservationRepository = new();
    private readonly Mock<IClientRepository> _clientRepository = new();
    private readonly Mock<ITableRepository> _tableRepository = new();
    private readonly IMapper _mapper = MapperFactory.Create();

    private ReservationApplicationService CreateService()
        => new(
            _reservationRepository.Object,
            _clientRepository.Object,
            _tableRepository.Object,
            new ReservationService(),
            _mapper);

    [Fact]
    public async Task GetModelsAndById_ReturnsMappedReservations()
    {
        var reservation = TestData.CreateReservation();
        _reservationRepository
            .Setup(repository => repository.GetAllAsync(It.IsAny<CancellationToken>(), true))
            .ReturnsAsync([reservation]);
        _reservationRepository
            .Setup(repository => repository.GetByIdAsync(reservation.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(reservation);

        var models = await CreateService().GetModelsAsync();
        var model = await CreateService().GetModelByIdAsync(reservation.Id);

        Assert.Single(models);
        Assert.NotNull(model);
        Assert.Equal(reservation.Client.Id, model.ClientId);
        Assert.Equal(reservation.Table.Id, model.TableId);
    }

    [Fact]
    public async Task Create_AddsReservationAndRejectsMissingClientOrTable()
    {
        var client = TestData.CreateClient();
        var table = TestData.CreateTable();
        var start = TestData.FutureStart;
        _clientRepository
            .Setup(repository => repository.GetByIdAsync(client.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(client);
        _tableRepository
            .Setup(repository => repository.GetByIdAsync(table.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(table);
        _reservationRepository
            .Setup(repository => repository.GetByDateAsync(start.Date, It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);
        _reservationRepository
            .Setup(repository => repository.AddAsync(It.IsAny<Reservation>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Reservation reservation, CancellationToken _) => reservation);

        var model = await CreateService().CreateModelAsync(
            new(client.Id, table.Id, start, start.AddHours(2), 2));
        Assert.NotNull(model);

        _clientRepository
            .Setup(repository => repository.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Client?)null);
        var withoutClient = await CreateService().CreateModelAsync(
            new(Guid.NewGuid(), table.Id, start, start.AddHours(2), 2));
        Assert.Null(withoutClient);

        _clientRepository
            .Setup(repository => repository.GetByIdAsync(client.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(client);
        _tableRepository
            .Setup(repository => repository.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Table?)null);
        var withoutTable = await CreateService().CreateModelAsync(
            new(client.Id, 99, start, start.AddHours(2), 2));
        Assert.Null(withoutTable);
    }

    [Fact]
    public async Task Create_RejectsBookedTableAndDomainValidation()
    {
        var client = TestData.CreateClient();
        var table = TestData.CreateTable();
        var start = TestData.FutureStart;
        _clientRepository
            .Setup(repository => repository.GetByIdAsync(client.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(client);
        _tableRepository
            .Setup(repository => repository.GetByIdAsync(table.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(table);
        _reservationRepository
            .Setup(repository => repository.GetByDateAsync(start.Date, It.IsAny<CancellationToken>()))
            .ReturnsAsync([TestData.CreateReservation(table: table, start: start)]);

        var booked = await CreateService().CreateModelAsync(
            new(client.Id, table.Id, start, start.AddHours(2), 2));
        Assert.Null(booked);

        table.MakeUnavailable();
        _reservationRepository
            .Setup(repository => repository.GetByDateAsync(start.Date, It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);
        await Assert.ThrowsAsync<TableNotAvailableException>(
            () => CreateService().CreateModelAsync(
                new(client.Id, table.Id, start, start.AddHours(2), 2)));
    }

    [Fact]
    public async Task CancelAndTransfer_ChangeReservation()
    {
        var reservation = TestData.CreateReservation();
        _reservationRepository
            .Setup(repository => repository.GetByIdAsync(reservation.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(reservation);
        _reservationRepository
            .Setup(repository => repository.UpdateAsync(reservation, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var cancelled = await CreateService().CancelModelAsync(reservation.Id);
        Assert.True(cancelled);
        Assert.Equal(ReservationStatus.Cancelled, reservation.Status);

        var transferable = TestData.CreateReservation();
        var newTable = TestData.CreateTable(id: 2, number: 6, seats: 2);
        var newStart = transferable.StartTime.AddDays(1).Date.AddHours(18);
        _reservationRepository
            .Setup(repository => repository.GetByIdAsync(transferable.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(transferable);
        _tableRepository
            .Setup(repository => repository.GetByIdAsync(newTable.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(newTable);
        _reservationRepository
            .Setup(repository => repository.GetByDateAsync(newStart.Date, It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);
        _reservationRepository
            .Setup(repository => repository.UpdateAsync(transferable, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var transferred = await CreateService().TransferModelAsync(
            new(transferable.Id, newTable.Id, newStart, newStart.AddHours(1), 2));

        Assert.True(transferred);
        Assert.Equal(newTable, transferable.Table);
    }

    [Fact]
    public async Task ExpireNoShow_ExpiresCandidatesAndHandlesEmptyList()
    {
        var first = TestData.CreateReservation();
        var second = TestData.CreateReservation();
        var now = first.StartTime.AddMinutes(20);
        _reservationRepository
            .Setup(repository => repository.GetNoShowCandidatesAsync(now, It.IsAny<CancellationToken>()))
            .ReturnsAsync([first, second]);
        _reservationRepository
            .Setup(repository => repository.UpdateAsync(It.IsAny<Reservation>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var count = await CreateService().ExpireNoShowModelsAsync(now);
        Assert.Equal(2, count);
        Assert.Equal(ReservationStatus.Expired, first.Status);

        _reservationRepository
            .Setup(repository => repository.GetNoShowCandidatesAsync(now, It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);
        var emptyCount = await CreateService().ExpireNoShowModelsAsync(now);
        Assert.Equal(0, emptyCount);
    }
}
