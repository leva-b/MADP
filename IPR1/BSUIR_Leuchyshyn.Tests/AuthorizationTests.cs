using System.Reflection;
using BSUIR_Leuchyshyn.API.Controllers;
using BSUIR_Leuchyshyn.Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Xunit;

namespace BSUIR_Leuchyshyn.Tests;

public class AuthorizationTests
{
    [Theory]
    [InlineData(nameof(DishesController.Create))]
    [InlineData(nameof(DishesController.Update))]
    [InlineData(nameof(DishesController.Delete))]
    public void WriteActionsRequireAdmin(string action)
    {
        var metadata = typeof(DishesController).GetMethod(action)!.GetCustomAttribute<AuthorizeAttribute>();
        Assert.Equal(AuthPolicies.Admin, metadata?.Policy);
    }

    [Theory]
    [InlineData(nameof(DishesController.GetList))]
    [InlineData(nameof(DishesController.GetById))]
    public void ReadActionsArePublic(string action) =>
        Assert.Null(typeof(DishesController).GetMethod(action)!.GetCustomAttribute<AuthorizeAttribute>());

    [Fact]
    public void AvatarAndDishFilesUseSeparatePolicies()
    {
        Assert.Equal(AuthPolicies.Admin, typeof(FilesController).GetCustomAttribute<AuthorizeAttribute>()?.Policy);
        Assert.Equal(AuthPolicies.AvatarUpload, typeof(AvatarsController).GetCustomAttribute<AuthorizeAttribute>()?.Policy);
    }
}
