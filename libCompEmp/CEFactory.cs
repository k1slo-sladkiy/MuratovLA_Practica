namespace libCompEmp;

public class CEFactory : IDisposable
{
    private readonly Repository _repo;
    private bool _disposed;

    public CEFactory(Repository repository)
    {
        _repo = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public Company CreateCompany(string companyName)
    {
        ThrowIfDisposed();
        var id = _repo.Context.Companies.Count == 0
            ? 1
            : _repo.Context.Companies.Max(c => c.Id) + 1;

        var company = new Company(companyName, id);
        _repo.Context.Companies.Add(company);
        return company;
    }

    public Employee? CreateEmployee(string employeeName, int companyId)
    {
        ThrowIfDisposed();
        var company = _repo.GetCompany(companyId);
        if (company is null) return null;

        var id = company.Employees.Count == 0
            ? 1
            : company.Employees.Max(e => e.Id) + 1;

        var employee = new Employee(employeeName, id, company);
        company.Employees.Add(employee);
        return employee;
    }

    public Employee? CreateEmployee(string employeeName, Company company)
    {
        if (company is null) return null;
        return CreateEmployee(employeeName, company.Id);
    }

    private void ThrowIfDisposed()
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(CEFactory));
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        GC.SuppressFinalize(this);
    }
}