using Xunit;
using libCompEmp;

namespace libCompEmp.Tests;

public class EmployeeTests
{
	private (ApplicationContext context, Repository repo, CEFactory factory) Setup()
	{
		var context = new ApplicationContext();
		var repo = new Repository(context);
		var factory = new CEFactory(repo);
		repo.FactoryRegistration(factory);
		return (context, repo, factory);
	}

	[Fact]
	public void AddEmployee_WithoutFactory_ReturnsNull()
	{
		var context = new ApplicationContext();
		var repo = new Repository(context);
		var company = new Company("Company", 1);
		context.Companies.Add(company);

		var result = repo.AddEmployee("John", company);

		Assert.Null(result);
	}

	[Fact]
	public void AddEmployee_ByCompanyObject_AddsToCompany()
	{
		var (context, repo, factory) = Setup();
		var company = repo.AddCompany("TestCorp");

		var employee = repo.AddEmployee("Иван", company!);

		Assert.NotNull(employee);
		Assert.Equal(1, employee.Id);
		Assert.Single(company!.Employees);
		Assert.Equal(company.Id, employee.CompanyId);
	}

	[Fact]
	public void AddEmployee_ByCompanyId_AddsToCompany()
	{
		var (context, repo, factory) = Setup();
		var company = repo.AddCompany("TestCorp");

		var employee = repo.AddEmployee("Петр", company!.Id);

		Assert.NotNull(employee);
		Assert.Equal(1, employee.Id);
		Assert.Single(company.Employees);
	}

	[Fact]
	public void AddEmployees_AddsMultipleToCompany()
	{
		var (context, repo, factory) = Setup();
		var company = repo.AddCompany("TestCorp");
		var employees = new List<Employee>
		{
			new Employee("Emp1", 0, company!.Id),
			new Employee("Emp2", 0, company.Id)
		};

		int count = repo.AddEmployees(employees, company);

		Assert.Equal(2, count);
		Assert.Equal(2, company.Employees.Count);
	}

	[Fact]
	public void GetEmployees_ReturnsListForCompany()
	{
		var (context, repo, factory) = Setup();
		var company = repo.AddCompany("TestCorp");
		repo.AddEmployee("A", company!);
		var emp = repo.AddEmployee("Имя", company!);

		var employees = repo.GetEmployees(company!);

		Assert.Equal(2, employees.Count());
	}

	[Fact]
	public void GetEmployee_ByIds_ReturnsCorrectEmployee()
	{
		var (context, repo, factory) = Setup();
		var company = repo.AddCompany("TestCorp");
		var emp = repo.AddEmployee("Искомый", company!);

		var result = repo.GetEmployee(emp!.Id, company!.Id);

		Assert.NotNull(result);
		Assert.Equal(emp.Id, result.Id);
		Assert.Equal("Искомый", result.Name);
	}

	[Fact]
	public void GetEmployee_ByInvalidIds_ReturnsNull()
	{
		var (context, repo, factory) = Setup();
		var company = repo.AddCompany("TestCorp");

		var result1 = repo.GetEmployee(999, company!.Id);
		var result2 = repo.GetEmployee(1, 999);

		Assert.Null(result1);
		Assert.Null(result2);
	}

	[Fact]
	public void UpdateEmployee_ChangesName()
	{
		var (context, repo, factory) = Setup();
		var company = repo.AddCompany("TestCorp");
		var emp = repo.AddEmployee("Старое имя", company!);
		var updatedData = new Employee("Новое имя", emp!.Id, company!.Id);

		var result = repo.UpdateEmployee(updatedData, company);

		Assert.NotNull(result);
		Assert.Equal("Новое имя", result.Name);
	}

	[Fact]
	public void RemoveEmployee_DeletesFromCompany()
	{
		var (context, repo, factory) = Setup();
		var company = repo.AddCompany("TestCorp");
		var emp = repo.AddEmployee("Удаляемый", company!);

		repo.RemoveEmployee(emp!, company!);

		Assert.Empty(company!.Employees);
	}
}