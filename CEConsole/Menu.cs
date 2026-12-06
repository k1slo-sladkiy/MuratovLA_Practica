using libCompEmp;

namespace CEConsole;

public class Menu
{
    private readonly Repository _repo;
    private readonly ApplicationContext _ctx;

    public Menu(Repository repo, ApplicationContext ctx)
    {
        _repo = repo;
        _ctx = ctx;
    }

    public void Run()
    {
        while (true)
        {
            Console.WriteLine("\n=== Меню ===");
            Console.WriteLine("1. Добавить компанию");
            Console.WriteLine("2. Показать компании");
            Console.WriteLine("3. Добавить сотрудника");
            Console.WriteLine("4. Показать сотрудников компании");
            Console.WriteLine("5. Очистить все данные");
            Console.WriteLine("0. Выход");
            var choice = ConsoleInput.ReadInt("Выбор: ");

            try
            {
                switch (choice)
                {
                    case 1: AddCompany(); break;
                    case 2: ViewUtils.PrintCompanies(_repo.GetCompanies()); break;
                    case 3: AddEmployee(); break;
                    case 4: ShowEmployees(); break;
                    case 5: _ctx.Companies.Clear(); Console.WriteLine("Данные очищены."); break;
                    case 0: return;
                    default: Console.WriteLine("Неизвестная команда."); break;
                }
            }
            catch (Exception ex)
            {
                ViewUtils.PrintError(ex.Message);
            }
        }
    }

    private void AddCompany()
    {
        var name = ConsoleInput.ReadNonEmptyString("Название компании: ");
        var c = _repo.AddCompany(name);
        Console.WriteLine(c is null ? "Не удалось добавить компанию." : $"Компания добавлена: ID={c.Id}");
    }

    private void AddEmployee()
    {
        var companyId = ConsoleInput.ReadInt("ID компании: ");
        var company = _repo.GetCompany(companyId);
        if (company is null) { ViewUtils.PrintError("Компания не найдена."); return; }

        var name = ConsoleInput.ReadNonEmptyString("Имя сотрудника: ");
        var e = _repo.AddEmployee(name, company);
        Console.WriteLine(e is null ? "Не удалось добавить сотрудника." : $"Сотрудник добавлен: ID={e.Id}");
    }

    private void ShowEmployees()
    {
        var companyId = ConsoleInput.ReadInt("ID компании: ");
        var company = _repo.GetCompany(companyId);
        if (company is null) { ViewUtils.PrintError("Компания не найдена."); return; }
        ViewUtils.PrintEmployees(company);
    }
}