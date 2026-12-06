using libCompEmp;
using Xunit;

namespace libCompEmp.Tests.Tests;

public class EmployeeTests
{
    private static (Repository repo, CEFactory factory, Company company) CreateSut()
    {
        var ctx = new ApplicationContext();
        var repo = new Repository(ctx);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("Company")!;
        return (repo, factory, company);
    }

    [Fact]
    public void AddEmployee_WithoutFactory_ReturnsNull()
    {
        var ctx = new ApplicationContext();
        var repo = new Repository(ctx);
        Assert.Null(repo.AddEmployee("E", 1));
    }

    [Fact]
    public void AddEmployee_ByCompanyObject_Works()
    {
        var (repo, _, company) = CreateSut();
        var emp = repo.AddEmployee("E", company);
        Assert.NotNull(emp);
        Assert.Equal("E", emp!.Name);
    }

    [Fact]
    public void AddEmployee_ByCompanyId_Works()
    {
        var (repo, _, company) = CreateSut();
        var emp = repo.AddEmployee("E", company.Id);
        Assert.NotNull(emp);
        Assert.Equal(company.Id, emp!.CompanyId);
    }

    [Fact]
    public void AddSeveralEmployees_IncrementalIdsWithinCompany()
    {
        var (repo, _, company) = CreateSut();
        var e1 = repo.AddEmployee("E1", company);
        var e2 = repo.AddEmployee("E2", company);
        Assert.Equal(1, e1!.Id);
        Assert.Equal(2, e2!.Id);
    }

    [Fact]
    public void GetEmployees_ReturnsAll()
    {
        var (repo, _, company) = CreateSut();
        repo.AddEmployee("E1", company);
        repo.AddEmployee("E2", company);
        Assert.Equal(2, repo.GetEmployees(company).Count());
    }

    [Fact]
    public void GetEmployeeById_Works()
    {
        var (repo, _, company) = CreateSut();
        var e = repo.AddEmployee("E", company);
        Assert.Equal(e, repo.GetEmployee(e!.Id, company.Id));
    }

    [Fact]
    public void GetEmployeeByInvalidIds_ReturnsNull()
    {
        var (repo, _, company) = CreateSut();
        Assert.Null(repo.GetEmployee(999, company.Id));
        Assert.Null(repo.GetEmployee(1, 999));
    }

    [Fact]
    public void UpdateEmployee_ChangesName()
    {
        var (repo, _, company) = CreateSut();
        var e = repo.AddEmployee("E", company);
        e!.Name = "Updated";
        var updated = repo.UpdateEmployee(e, company);
        Assert.Equal("Updated", updated!.Name);
    }

    [Fact]
    public void RemoveEmployee_Works()
    {
        var (repo, _, company) = CreateSut();
        var e = repo.AddEmployee("E", company);
        repo.RemoveEmployee(e!, company);
        Assert.Empty(repo.GetEmployees(company));
    }
}