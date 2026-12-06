using libCompEmp;
namespace CEConsole;

public static class ViewUtils
{
    public static void PrintCompany(CompanyDto company)
    {
        Console.WriteLine($"  [{company.Id}] {company.Name} (Сотрудников: {company.Employees.Count})");
        foreach (var emp in company.Employees) PrintEmployee(emp);
    }
    public static void PrintEmployee(EmployeeDto employee) => Console.WriteLine($"     - [{employee.Id}] {employee.Name}");
    public static void PrintError(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"  Ошибка: {message}");
        Console.ResetColor();
    }
}