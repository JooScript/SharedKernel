using Moq;
using SharedKernel.App.Dtos.User;

namespace SharedKernel.Api.Tests.Controllers;

public partial class AuthControllerTests
{
    [Fact]
    public async Task CreateAdmin_WhenServiceSucceeds_ReturnsOk()
    {
        _userCmd
            .Setup(command => command.CreateAdminAsync(It.IsAny<CreateUserDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new UserResultDto { Success = true });

        var result = await _sut.CreateAdmin(CreateUserDto(), CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<ApiResponse<string>>(ok.Value);
        Assert.True(response.Success);
        Assert.Equal("Please Confirm The Email", response.Data);
    }

    [Fact]
    public async Task CreateUser_WhenServiceSucceeds_ReturnsOk()
    {
        _userCmd
            .Setup(command => command.CreateUserAsync(It.IsAny<CreateUserDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new UserResultDto { Success = true });

        var result = await _sut.CreateUser(CreateUserDto(), CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<ApiResponse<string>>(ok.Value);
        Assert.True(response.Success);
        Assert.Equal("Please Confirm The Email", response.Data);
    }

    [Fact]
    public async Task Register_WhenServiceSucceeds_ReturnsOk()
    {
        _userCmd
            .Setup(command => command.CreateUserAsync(It.IsAny<CreateUserDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new UserResultDto { Success = true });

        var result = await _sut.Register(CreateUserDto(), CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<ApiResponse<string>>(ok.Value);
        Assert.True(response.Success);
        Assert.Equal("Please Confirm The Email", response.Data);
    }

    [Fact]
    public async Task LogOut_WhenCalled_ReturnsSuccessAndLogsOut()
    {
        _userCmd
            .Setup(command => command.LogoutAsync())
            .Returns(Task.CompletedTask);

        var result = await _sut.LogOut();

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<ApiResponse<bool>>(ok.Value);
        Assert.True(response.Success);
        Assert.True(response.Data);
        _userCmd.Verify(command => command.LogoutAsync(), Times.Once);
    }

    [Fact]
    public async Task ConfirmEmail_WhenConfirmed_ReturnsOk()
    {
        _userCmd
            .Setup(command => command.ConfirmEmailAsync("user@example.com", "token", It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var result = await _sut.ConfirmEmail("user@example.com", "token", CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<ApiResponse<bool>>(ok.Value);
        Assert.True(response.Success);
        Assert.True(response.Data);
    }

    [Fact]
    public async Task ForgotPassword_WhenSent_ReturnsOk()
    {
        _userCmd
            .Setup(command => command.SendPasswordResetTokenAsync("user@example.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var result = await _sut.ForgotPassword(CreateForgotPasswordDto(), CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<ApiResponse<bool>>(ok.Value);
        Assert.True(response.Success);
        Assert.True(response.Data);
    }

    [Fact]
    public async Task ResetPassword_WhenReset_ReturnsOk()
    {
        _userCmd
            .Setup(command => command.ResetPasswordAsync(It.IsAny<ResetPasswordDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var result = await _sut.ResetPassword(CreateResetPasswordDto(), CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<ApiResponse<bool>>(ok.Value);
        Assert.True(response.Success);
        Assert.True(response.Data);
    }

}
