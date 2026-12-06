namespace libCompEmp;

public class Repository : IRepository
{
    public ApplicationContext Context { get; }
    public CEFactory? Factory { get; set; }

    public Repository(ApplicationContext context) => Context = context;

    public Company? AddCompany(string companyName) => Factory?.CreateCompany(companyName);
    public int AddCompanies(List<Company> companieslist)
    {
        if (Factory == null) return 0;
        foreach (var comp in companieslist) Factory.CreateCompany(comp.Name);
        return companieslist.Count;
    }
    public Company? UpdateCompany(Company company)
    {
        var existing = GetCompany(company.Id);
        if (existing == null) return null;
        existing.Name = company.Name; return existing;
    }
    public void RemoveCompany(Company company) => Context.Companies.Remove(company);
    public IEnumerable<Company> GetCompanies() => Context.Companies;
    public Company? GetCompany(int id) => Context.Companies.FirstOrDefault(c => c.Id == id);

    public Employee? AddEmployee(string employeeName, Company company) => Factory?.CreateEmployee(employeeName, company);
    public Employee? AddEmployee(string employeeName, int companyId) => Factory?.CreateEmployee(employeeName, companyId);
    public int AddEmployees(List<Employee> emplist, Company company)
    {
        if (Factory == null) return 0;
        foreach (var emp in emplist) Factory.CreateEmployee(emp.Name, company);
        return emplist.Count;
    }
    public Employee? UpdateEmployee(Employee employee, Company company)
    {
        var existing = GetEmployee(employee.Id, company.Id);
        if (existing == null) return null;
        existing.Name = employee.Name; return existing;
    }
    public void RemoveEmployee(Employee employee, Company company) => company.Employees.Remove(employee);
    public IEnumerable<Employee> GetEmployees(Company company) => company.Employees;
    public Employee? GetEmployee(int employeeId, int companyId) => GetCompany(companyId)?.Employees.FirstOrDefault(e => e.Id == employeeId);
}