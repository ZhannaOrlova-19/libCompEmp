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
		_factory = factory;
	}
	public Company? AddCompany(string companyName)
	{
		return _factory?.CreateCompany(companyName);
	}

	public int AddCompanies(List<Company> companieslist)
	{
		if (companieslist == null || companieslist.Count == 0) return 0;

		int count = 0;
		foreach (var company in companieslist)
		{
			if (company != null)
			{
				Context.Companies.Add(company);
				count++;
			}
		}
		return count;
	}
	public Company? UpdateCompany(Company company)
	{
		if (company == null) return null;

		var existing = Context.Companies.FirstOrDefault(c => c.Id == company.Id);
		if (existing == null) return null;

		existing.Name = company.Name;
		return existing;
	}
	public void RemoveCompany(Company company)
	{
		if (company == null) return;
		Context.Companies.Remove(company);
	}
	public IEnumerable<Company> GetCompanies()
	{
		return Context.Companies;
	}
	public Company? GetCompany(int id)
	{
		return Context.Companies.FirstOrDefault(c => c.Id == id);
	}
	public Employee? AddEmployee(string employeeName, Company company)
	{
		return _factory?.CreateEmployee(employeeName, company);
	}
	public Employee? AddEmployee(string employeeName, int companyId)
	{
		return _factory?.CreateEmployee(employeeName, companyId);
	}
	public int AddEmployees(List<Employee> emplist, Company company)
	{
		if (emplist == null || company == null) return 0;

		int count = 0;
		foreach (var emp in emplist)
		{
			if (emp != null)
			{
				if (emp.Id == 0)
				{
					int newId = company.Employees.Count == 0 ? 1 : company.Employees.Max(e => e.Id) + 1;
					var newEmp = new Employee(emp.Name, newId, company);
					company.Employees.Add(newEmp);
				}
				else
				{
					company.Employees.Add(emp);
				}
				count++;
			}
		}
		return count;
	}
	public Employee? UpdateEmployee(Employee employee, Company company)
	{
		if (employee == null || company == null) return null;

		var existing = company.Employees.FirstOrDefault(e => e.Id == employee.Id);
		if (existing == null) return null;

		existing.Name = employee.Name;
		return existing;
	}
	public void RemoveEmployee(Employee employee, Company company)
	{
		if (employee == null || company == null) return;
		company.Employees.Remove(employee);
	}
	public IEnumerable<Employee> GetEmployees(Company company)
	{
		return company?.Employees ?? Enumerable.Empty<Employee>();
	}
	public Employee? GetEmployee(int employeeId, int companyId)
	{
		var company = Context.Companies.FirstOrDefault(c => c.Id == companyId);
		return company?.Employees.FirstOrDefault(e => e.Id == employeeId);
	}
}
