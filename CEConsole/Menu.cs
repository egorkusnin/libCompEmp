using libCompEmp;
namespace CEConsole;

public class Menu
{
    private readonly Repository _repo;
    public Menu(Repository repo) => _repo = repo;

    public void Run()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== ГЛАВНОЕ МЕНЮ ===");
            Console.WriteLine("1. Управление компаниями");
            Console.WriteLine("2. Управление сотрудниками");
            Console.WriteLine("3. Просмотр всех данных");
            Console.WriteLine("4. Очистить все данные");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите опцию: ");
            switch (Console.ReadLine())
            {
                case "1": CompanyMenu(); break;
                case "2": EmployeeMenu(); break;
                case "3": ViewData(); break;
                case "4": _repo.Context.Companies.Clear(); break;
                case "0": return;
                default: ViewUtils.PrintError("Неверный пункт"); Console.ReadKey(); break;
            }
        }
    }

    private void CompanyMenu()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("--- КОМПАНИИ ---\n1. Добавить\n2. Удалить\n3. Обновить\n0. Назад");
            try
            {
                switch (Console.ReadLine())
                {
                    case "1": _repo.AddCompany(ConsoleInput.ReadString("Имя: ")); break;
                    case "2": var c = _repo.GetCompany(ConsoleInput.ReadInt("ID: ")); if (c != null) _repo.RemoveCompany(c); break;
                    case "3": var cu = _repo.GetCompany(ConsoleInput.ReadInt("ID: ")); if (cu != null) cu.Name = ConsoleInput.ReadString("Новое имя: "); break;
                    case "0": return;
                }
            }
            catch (Exception ex) { ViewUtils.PrintError(ex.Message); }
            Console.ReadKey();
        }
    }

    private void EmployeeMenu()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("--- СОТРУДНИКИ ---\n1. Добавить\n2. Удалить\n0. Назад");
            try
            {
                switch (Console.ReadLine())
                {
                    case "1": _repo.AddEmployee(ConsoleInput.ReadString("Имя: "), ConsoleInput.ReadInt("ID компании: ")); break;
                    case "2": var c = _repo.GetCompany(ConsoleInput.ReadInt("ID компании: ")); if (c != null) { var e = _repo.GetEmployee(ConsoleInput.ReadInt("ID сотр: "), c.Id); if (e != null) _repo.RemoveEmployee(e, c); } break;
                    case "0": return;
                }
            }
            catch (Exception ex) { ViewUtils.PrintError(ex.Message); }
            Console.ReadKey();
        }
    }

    private void ViewData()
    {
        Console.Clear();
        foreach (var comp in _repo.GetCompanies())
        {
            var dto = new CompanyDto { Id = comp.Id, Name = comp.Name };
            foreach (var emp in comp.Employees) dto.Employees.Add(new EmployeeDto { Id = emp.Id, Name = emp.Name });
            ViewUtils.PrintCompany(dto);
        }
        Console.ReadKey();
    }
}