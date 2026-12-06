using libCompEmp;

namespace CEConsole;

public static class ViewUtils
{
    public static void PrintCompanies(IEnumerable<Company> companies)
    {
        Console.WriteLine("--- Компании ---");
        foreach (var c in companies)
            Console.WriteLine($"ID: {c.Id}, Name: {c.Name}, Employees: {c.Employees.Count}");
    }

    public static void PrintEmployees(Company company)
    {
        Console.WriteLine($"--- Сотрудники компании {company.Name} ---");
        foreach (var e in company.Employees)
            Console.WriteLine($"ID: {e.Id}, Name: {e.Name}, CompanyId: {e.CompanyId}");
    }

    public static void PrintError(string message)
        => Console.WriteLine($"Ошибка: {message}");
}