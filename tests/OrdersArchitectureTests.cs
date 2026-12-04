using NetArchTest.Rules;
using Shop.Orders.Application.Orders.CreateOrder;
using Shop.Orders.Domain.Orders;

namespace Shop.ArchitectureTests;

public sealed class OrdersArchitectureTests
{
    private static readonly System.Reflection.Assembly Domain = typeof(Order).Assembly;
    private static readonly System.Reflection.Assembly Application = typeof(CreateOrderHandler).Assembly;

    [Fact]
    public void Domain_ShouldNotDependOn_AnyOtherLayerOrEfCore()
    {
        var result = Types.InAssembly(Domain)
            .ShouldNot()
            .HaveDependencyOnAny(
                "Shop.Orders.Application",
                "Shop.Orders.Infrastructure",
                "Shop.Orders.Api",
                "Microsoft.EntityFrameworkCore")
            .GetResult();

        Assert.True(result.IsSuccessful, Describe(result));
    }

    [Fact]
    public void Application_ShouldNotDependOn_InfrastructureOrApi()
    {
        var result = Types.InAssembly(Application)
            .ShouldNot()
            .HaveDependencyOnAny("Shop.Orders.Infrastructure", "Shop.Orders.Api")
            .GetResult();

        Assert.True(result.IsSuccessful, Describe(result));
    }

    [Fact]
    public void Orders_ShouldNotReference_OtherServices()
    {
        var result = Types.InAssemblies([Domain, Application])
            .ShouldNot()
            .HaveDependencyOnAny("Shop.Payments", "Shop.Catalog")
            .GetResult();

        Assert.True(result.IsSuccessful, Describe(result));
    }

    [Fact]
    public void Handlers_ShouldBeSealed()
    {
        var result = Types.InAssembly(Application)
            .That().HaveNameEndingWith("Handler")
            .Should().BeSealed()
            .GetResult();

        Assert.True(result.IsSuccessful, Describe(result));
    }

    private static string Describe(TestResult result) =>
        result.FailingTypeNames is null
            ? string.Empty
            : "Violations: " + string.Join(", ", result.FailingTypeNames);
}