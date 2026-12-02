using AutoMapper;
using Moq;
using Restaurant.Application.Services;
using Restaurant.Domain.Entities;
using Restaurant.Domain.Repositories.Abstractions;
using Restaurant.Tests.TestHelpers;
using Xunit;

namespace Restaurant.Tests.Application;

public class ClientApplicationServiceTests
{
    private readonly Mock<IClientRepository> _repository = new();
    private readonly IMapper _mapper = MapperFactory.Create();

    private ClientApplicationService CreateService() => new(_repository.Object, _mapper);

    [Fact]
    public async Task GetModelsAndById_ReturnsMappedClients()
    {
        var client = TestData.CreateClient();
        _repository
            .Setup(repository => repository.GetAllAsync(It.IsAny<CancellationToken>(), true))
            .ReturnsAsync([client]);
        _repository
            .Setup(repository => repository.GetByIdAsync(client.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(client);

        var models = await CreateService().GetModelsAsync();
        var model = await CreateService().GetModelByIdAsync(client.Id);

        Assert.Single(models);
        Assert.NotNull(model);
        Assert.Equal(client.Name.Value, model.Name);
        Assert.Equal(client.Phone.Value, model.Phone);
    }

    [Fact]
    public async Task Create_AddsClientAndRejectsDuplicatePhone()
    {
        var created = TestData.CreateClient();
        _repository
            .Setup(repository => repository.GetByPhoneAsync(TestData.ClientPhone, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Client?)null);
        _repository
            .Setup(repository => repository.AddAsync(It.IsAny<Client>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(created);

        var model = await CreateService().CreateModelAsync(
            new(TestData.ClientName, TestData.ClientPhone));

        Assert.NotNull(model);
        Assert.Equal(created.Id, model.Id);

        _repository
            .Setup(repository => repository.GetByPhoneAsync(TestData.ClientPhone, It.IsAny<CancellationToken>()))
            .ReturnsAsync(created);
        var duplicate = await CreateService().CreateModelAsync(
            new(TestData.ClientName, TestData.ClientPhone));

        Assert.Null(duplicate);
    }

    [Fact]
    public async Task UpdateAndDelete_ChangeAndRemoveClient()
    {
        var client = TestData.CreateClient();
        _repository
            .Setup(repository => repository.GetByIdAsync(client.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(client);
        _repository
            .Setup(repository => repository.GetByPhoneAsync("+79007654321", It.IsAny<CancellationToken>()))
            .ReturnsAsync((Client?)null);
        _repository
            .Setup(repository => repository.UpdateAsync(client, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _repository
            .Setup(repository => repository.DeleteAsync(client, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var updated = await CreateService().UpdateModelAsync(
            new(client.Id, "Анна Петрова", "+79007654321"));
        var deleted = await CreateService().DeleteModelAsync(client.Id);

        Assert.True(updated);
        Assert.True(deleted);
        Assert.Equal("Анна Петрова", client.Name.Value);
    }
}
