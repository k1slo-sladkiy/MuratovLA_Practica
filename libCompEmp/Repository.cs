namespace libCompEmp;

public class Repository : IRepository
{
    private CEFactory? _factory;
    public ApplicationContext Context { get; }

    public Repository(ApplicationContext context)
    {
        Context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public void FactoryRegistration(CEFactory factory)
    {
        _factory = factory ?? throw new ArgumentNullException(nameof(factory));
    }

    public Company? AddCompany(string companyName)
        => _factory?.CreateCompany(companyName);

    public int AddCompanies(List<Company> companieslist)
    {
        if (companieslist is null) throw new ArgumentNullException(nameof(companieslist));
        int added = 0;
        foreach (var c in companieslist)
        {
            if (c is null) continue;
            Context.Companies.Add(c);
            added++;
        }
        return added;
    }

    public Company? UpdateCompany(Company company)
    {
        if (company is null) return null;
        var existing = GetCompany(company.Id);
        if (existing is null) return null;
        existing.Name = company.Name;
        return existing;
    }

    public void RemoveCompany(Company company)
    {
        if (company is null) return;
        Context.Companies.Remove(company);
        foreach (var emp in company.Employees)
            emp.Company = null;
    }

    public IEnumerable<Company> GetCompanies() => Context.Companies;

    public Company? GetCompany(int id)
        => Context.Companies.FirstOrDefault(c => c.Id == id);

    public Employee? AddEmployee(string employeeName, Company company)
    {
        if (company is null) return null;
        return _factory?.CreateEmployee(employeeName, company);
    }

    public Employee? AddEmployee(string employeeName, int companyId)
        => _factory?.CreateEmployee(employeeName, companyId);

    public int AddEmployees(List<Employee> emplist, Company company)
    {
        if (emplist is null || company is null) return 0;
        int added = 0;
        foreach (var e in emplist)
        {
            if (e is null) continue;
            company.Employees.Add(e);
            added++;
        }
        return added;
    }

    public Employee? UpdateEmployee(Employee employee, Company company)
    {
        if (employee is null || company is null) return null;
        var existing = GetEmployee(employee.Id, company.Id);
        if (existing is null) return null;
        existing.Name = employee.Name;
        return existing;
    }

    public void RemoveEmployee(Employee employee, Company company)
    {
        if (employee is null || company is null) return;
        company.Employees.Remove(employee);
    }

    public IEnumerable<Employee> GetEmployees(Company company)
        => company?.Employees ?? Enumerable.Empty<Employee>();

    public Employee? GetEmployee(int employeeId, int companyId)
    {
        var company = GetCompany(companyId);
        return company?.Employees.FirstOrDefault(e => e.Id == employeeId);
    }
}