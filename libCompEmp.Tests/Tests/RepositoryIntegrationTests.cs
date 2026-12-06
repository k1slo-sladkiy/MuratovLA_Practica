using libCompEmp;
using Xunit;

namespace libCompEmp.Tests.Tests;

public class RepositoryIntegrationTests
{
    [Fact]
    public void FactoryCreateCompany_AddsToContext()
    {
        var ctx = new ApplicationContext();
        var repo = new Repository(ctx);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var c = factory.CreateCompany("C");
        Assert.Contains(c, ctx.Companies);
    }

    [Fact]
    public void FactoryCreateEmployee_AddsToCompany()
    {
        var ctx = new ApplicationContext();
        var repo = new Repository(ctx);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var c = factory.CreateCompany("C");
        var e = factory.CreateEmployee("E", c.Id);
        Assert.Contains(e, c.Employees);
    }

    [Fact]
    public void RemovingCompany_NullsEmployeeCompanyReference()
    {
        var ctx = new ApplicationContext();
        var repo = new Repository(ctx);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var c = repo.AddCompany("C")!;
        var e = repo.AddEmployee("E", c)!;
        repo.RemoveCompany(c);
        Assert.Null(e.Company);
    }

    [Fact]
    public void DisposedFactory_ThrowsObjectDisposed()
    {
        var ctx = new ApplicationContext();
        var repo = new Repository(ctx);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        factory.Dispose();
        Assert.Throws<ObjectDisposedException>(() => factory.CreateCompany("X"));
    }
}