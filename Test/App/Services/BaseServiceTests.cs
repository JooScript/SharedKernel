using Moq;
using SharedKernel.App.Abstractions.Repos;
using SharedKernel.App.Abstractions.Services.Auth;
using SharedKernel.App.Exceptions;
using SharedKernel.App.Test.Infrastructure;
using SharedKernel.Domains.Types;

namespace SharedKernel.App.Test.Services;

public class BaseServiceTests
{
    private static readonly Guid UserId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid EntityId = Guid.Parse("22222222-2222-2222-2222-222222222222");

    private readonly Mock<ISharedKernelTableCmdRepo<TestEntity>> _cmdRepo = new();
    private readonly Mock<ISharedKernelTableQryRepo<TestEntity>> _qryRepo = new();
    private readonly Mock<IUserQry> _userQry = new();

    private TestService CreateSut()
    {
        _userQry.SetupGet(u => u.LoggedInUserId).Returns(UserId);
        _userQry.Setup(u => u.GetLoggedInUserId()).Returns(UserId);

        return new TestService(_cmdRepo.Object, _qryRepo.Object, _userQry.Object);
    }

    [Fact]
    public async Task GetByIdAsync_WhenMissing_ReturnsNull()
    {
        var sut = CreateSut();
        _qryRepo
            .Setup(r => r.GetByIdAsync(EntityId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((TestEntity?)null);

        var result = await sut.GetByIdAsync(EntityId, CancellationToken.None);

        Assert.Null(result);
    }

    [Fact]
    public async Task IsExistsAsync_WithId_DelegatesToRepo()
    {
        var sut = CreateSut();

        _qryRepo
            .Setup(r => r.IsExistsAsync(EntityId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var result = await sut.IsExistsAsync(EntityId, CancellationToken.None);

        Assert.True(result);
    }

    [Fact]
    public async Task AddAsync_NormalizesEntityAndReturnsResult()
    {
        var sut = CreateSut();
        TestEntity? captured = null;

        _cmdRepo
            .Setup(r => r.AddAsync(It.IsAny<TestEntity>(), It.IsAny<CancellationToken>()))
            .Callback<TestEntity, CancellationToken>((entity, _) => captured = entity)
            .ReturnsAsync(SaveResultType.Ok(EntityId));

        var result = await sut.AddAsync(new TestDto { Id = Guid.NewGuid(), Name = "New", Value = 3 }, CancellationToken.None);

        Assert.True(result.Success);
        Assert.Equal(EntityId, result.Id);
        Assert.NotNull(captured);
        Assert.Equal(Guid.Empty, captured!.Id);
        Assert.Equal(UserId, captured.CreatedBy);
        Assert.NotEqual(default, captured.CreatedAt);
        Assert.Equal("New", captured.Name);
    }

    [Fact]
    public async Task AddAsync_WhenEntityIsNull_ThrowsBusinessLogicException()
    {
        var sut = CreateSut();
        sut.ReturnNullEntity = true;

        await Assert.ThrowsAsync<BusinessLogicException>(
            () => sut.AddAsync(new TestDto { Name = "New" }, CancellationToken.None));
    }

    [Fact]
    public async Task AddAsync_WhenRepositoryThrows_ThrowsBusinessLogicException()
    {
        var sut = CreateSut();
        _cmdRepo
            .Setup(r => r.AddAsync(It.IsAny<TestEntity>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("db failure"));

        await Assert.ThrowsAsync<BusinessLogicException>(
            () => sut.AddAsync(new TestDto { Name = "New" }, CancellationToken.None));
    }

    [Fact]
    public async Task UpdateAsync_WhenAllowed_NormalizesAndUpdates()
    {
        var sut = CreateSut();
        TestEntity? captured = null;

        _cmdRepo
            .Setup(r => r.UpdateAsync(It.IsAny<TestEntity>(), It.IsAny<CancellationToken>()))
            .Callback<TestEntity, CancellationToken>((entity, _) => captured = entity)
            .ReturnsAsync(true);

        var result = await sut.UpdateAsync(new TestDto { Id = EntityId, Name = "Updated" }, CancellationToken.None);

        Assert.True(result);
        Assert.NotNull(captured);
        Assert.Equal(EntityId, captured!.Id);
        Assert.Equal("Updated", captured.Name);
        Assert.Equal(UserId, captured.UpdatedBy);
        Assert.NotNull(captured.UpdatedAt);
    }

    [Fact]
    public async Task UpdateAsync_WhenNotAllowed_ReturnsFalseWithoutCallingRepo()
    {
        var sut = CreateSut();
        sut.CanUpdate = false;

        var result = await sut.UpdateAsync(new TestDto { Id = EntityId }, CancellationToken.None);

        Assert.False(result);
        _cmdRepo.Verify(
            r => r.UpdateAsync(It.IsAny<TestEntity>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

}
