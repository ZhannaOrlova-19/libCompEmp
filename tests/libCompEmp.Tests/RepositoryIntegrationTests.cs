using Xunit;
using libCompEmp;

namespace libCompEmp.Tests;

public class RepositoryIntegrationTests
{
	[Fact]
	public void DeleteCompany_Integration_EmployeesRetainCompanyId()
	{
		var context = new ApplicationContext();
		var repo = new Repository(context);
		using var factory = new CEFactory(repo);
		repo.FactoryRegistration(factory);

		var company = repo.AddCompany("Интеграционная компания");
		var employee = repo.AddEmployee("Сотрудник", company!);

		repo.RemoveCompany(company!);

		Assert.Empty(context.Companies);

		Assert.NotNull(employee);
		Assert.Equal(company!.Id, employee.CompanyId);
	}

	[Fact]
	public void DisposeFactory_ThenCreate_ThrowsObjectDisposedException()
	{
		var context = new ApplicationContext();
		var repo = new Repository(context);
		var factory = new CEFactory(repo);
		repo.FactoryRegistration(factory);

		factory.Dispose();

		Assert.Throws<ObjectDisposedException>(() => factory.CreateCompany("Нельзя создать"));
	}

	[Fact]
	public void MultipleCompanies_EmployeesIdsAreIndependent()
	{
		var context = new ApplicationContext();
		var repo = new Repository(context);
		using var factory = new CEFactory(repo);
		repo.FactoryRegistration(factory);

		var comp1 = repo.AddCompany("Компания 1");
		var comp2 = repo.AddCompany("Компания 2");

		var emp1 = repo.AddEmployee("Сотрудник А", comp1!);
		var emp2 = repo.AddEmployee("Сотрудник Б", comp2!);
		var emp3 = repo.AddEmployee("Сотрудник В", comp2!);

		Assert.Equal(1, emp1!.Id);
		Assert.Equal(1, emp2!.Id);
		Assert.Equal(2, emp3!.Id);
	}
}