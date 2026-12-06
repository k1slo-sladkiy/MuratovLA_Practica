using libCompEmp;
using Xunit;

namespace libCompEmp.Tests.Tests;

public class CompanyTests
{
    private static (Repository repo, CEFactory factory) CreateSut()
    {
        var ctx = new ApplicationContext();
        var repo = new Repository(ctx);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        return (repo, factory);
    }

    [Fact]
    public void AddCompany_WithoutFactory_ReturnsNull()
    {
        var ctx = new ApplicationContext();
        var repo = new Repository(ctx);
        Assert.Null(repo.AddCompany("Test"));
    }

    [Fact]
    public void AddCompany_WithFactory_AddsCompany()
    {
        var (repo, _) = CreateSut();
        var company = repo.AddCompany("Test");
        Assert.NotNull(company);
        Assert.Equal("Test", company!.Name);
        Assert.Single(repo.GetCompanies());
    }

    [Fact]
    public void AddSeveralCompanies_AssignsIncrementalIds()
    {
        var (repo, _) = CreateSut();
        var c1 = repo.AddCompany("A");
        var c2 = repo.AddCompany("B");
        Assert.Equal(1, c1!.Id);
        Assert.Equal(2, c2!.Id);
    }

    [Fact]
    public void GetCompanies_ReturnsAll()
    {
        var (repo, _) = CreateSut();
        repo.AddCompany("A");
        repo.AddCompany("B");
        Assert.Equal(2, repo.GetCompanies().Count());
    }

    [Fact]
    public void GetCompanyById_ReturnsCompany()
    {
        var (repo, _) = CreateSut();
        var c = repo.AddCompany("A");
        Assert.Equal(c, repo.GetCompany(c!.Id));
    }

    [Fact]
    public void GetCompanyByInvalidId_ReturnsNull()
    {
        var (repo, _) = CreateSut();
        Assert.Null(repo.GetCompany(999));
    }

    [Fact]
    public void UpdateCompany_ChangesName()
    {
        var (repo, _) = CreateSut();
        var c = repo.AddCompany("A");
        c!.Name = "Updated";
        var updated = repo.UpdateCompany(c);
        Assert.Equal("Updated", updated!.Name);
    }

    [Fact]
    public void RemoveCompany_RemovesFromContext()
    {
        var (repo, _) = CreateSut();
        var c = repo.AddCompany("A");
        repo.RemoveCompany(c!);
        Assert.Empty(repo.GetCompanies());
    }
}