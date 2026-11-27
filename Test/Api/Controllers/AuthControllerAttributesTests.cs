using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using SharedKernel.Api.Controllers.Auth;
using SharedKernel.App.Constants;

namespace SharedKernel.Api.Tests.Controllers;

public class AuthControllerAttributesTests
{
    [Fact]
    public void Controller_RequiresAdminRoleAndHasExpectedRoute()
    {
        var type = typeof(SharedKernelAuthController);

        var authorize = type.GetCustomAttribute<AuthorizeAttribute>();
        var apiController = type.GetCustomAttribute<ApiControllerAttribute>();
        var route = type.GetCustomAttribute<RouteAttribute>();

        Assert.NotNull(authorize);
        Assert.Equal(SystemRoles.Admin, authorize.Roles);
        Assert.NotNull(apiController);
        Assert.NotNull(route);
        Assert.Equal("api/v1/auth", route.Template);
    }

    [Theory]
    [InlineData(nameof(SharedKernelAuthController.CreateUser))]
    [InlineData(nameof(SharedKernelAuthController.LogIn))]
    [InlineData(nameof(SharedKernelAuthController.ConfirmEmail))]
    [InlineData(nameof(SharedKernelAuthController.ForgotPassword))]
    [InlineData(nameof(SharedKernelAuthController.ResetPassword))]
    [InlineData(nameof(SharedKernelAuthController.RefreshAccessToken))]
    [InlineData(nameof(SharedKernelAuthController.RefreshRefreshToken))]
    [InlineData(nameof(SharedKernelAuthController.Register))]
    public void AnonymousEndpoint_AllowsAnonymousAccess(string methodName)
    {
        var method = typeof(SharedKernelAuthController)
            .GetMethod(methodName, BindingFlags.Instance | BindingFlags.Public);

        Assert.NotNull(method);
        Assert.NotNull(method.GetCustomAttribute<AllowAnonymousAttribute>());
    }

    [Fact]
    public void AdminEndpoints_DoNotAllowAnonymousAccess()
    {
        var type = typeof(SharedKernelAuthController);

        Assert.Null(type.GetMethod(nameof(SharedKernelAuthController.CreateAdmin))!
            .GetCustomAttribute<AllowAnonymousAttribute>());
        Assert.Null(type.GetMethod(nameof(SharedKernelAuthController.LogOut))!
            .GetCustomAttribute<AllowAnonymousAttribute>());
    }

    private sealed class AttributesTestDbContext : Microsoft.EntityFrameworkCore.DbContext;
}
