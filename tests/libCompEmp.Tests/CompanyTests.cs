using Xunit;
using libCompEmp;

namespace libCompEmp.Tests;

public class CompanyTests
{
	[Fact]
	public void AddCompany_WithoutFactory_ReturnsNull()
	{
		var context = new ApplicationContext();
		var repo = new Repository(context);

		var result = repo.AddCompany("Test Company");

		Assert.Null(result);
		Assert.Empty(context.Companies);
	}

	[Fact]
	public void AddCompany_WithFactory_AddsToContext()
	{
		var context = new ApplicationContext();
		var repo = new Repository(context);
		using var factory = new CEFactory(repo);
		repo.FactoryRegistration(factory);

		var company = repo.AddCompany("ООО Вектор");

		Assert.NotNull(company);
		Assert.Equal(1, company.Id);
		Assert.Equal("ООО Вектор", company.Name);
		Assert.Single(context.Companies);
		Assert.Contains(company, context.Companies);
	}

	[Fact]
	public void AddCompanies_AddsMultipleCompanies()
	{
		var context = new ApplicationContext();
		var repo = new Repository(context);
		var companies = new List<Company>
		{
			new Company("Компания 1", 1),
			new Company("Компания 2", 2)
		};

		int addedCount = repo.AddCompanies(companies);

		Assert.Equal(2, addedCount);
		Assert.Equal(2, context.Companies.Count);
	}

	[Fact]
	public void GetCompanies_ReturnsAllCompanies()
	{
		var context = new ApplicationContext();
		var repo = new Repository(context);
		using var factory = new CEFactory(repo);
		repo.FactoryRegistration(factory);
		repo.AddCompany("A");
		repo.AddCompany("B");

		var result = repo.GetCompanies();

		Assert.Equal(2, result.Count());
	}

	[Fact]
	public void GetCompany_ById_ReturnsCorrectCompany()
	{
		var context = new ApplicationContext();
		var repo = new Repository(context);
		using var factory = new CEFactory(repo);
		repo.FactoryRegistration(factory);
		var expected = repo.AddCompany("Искомоя компания");

		var result = repo.GetCompany(expected!.Id);

		Assert.NotNull(result);
		Assert.Equal(expected.Id, result.Id);
	}

	[Fact]
	public void GetCompany_ByInvalidId_ReturnsNull()
	{
		var context = new ApplicationContext();
		var repo = new Repository(context);

		var result = repo.GetCompany(999);

		Assert.Null(result);
	}

	[Fact]
	public void UpdateCompany_ChangesName()
	{
		var context = new ApplicationContext();
		var repo = new Repository(context);
		using var factory = new CEFactory(repo);
		repo.FactoryRegistration(factory);
		var company = repo.AddCompany("Старое имя");

		var updatedCompany = new Company("Новое имя", company!.Id);

		var result = repo.UpdateCompany(updatedCompany);

		Assert.NotNull(result);
		Assert.Equal("Новое имя", result.Name);
	}

	[Fact]
	public void RemoveCompany_DeletesCompanyFromContext()
	{
		var context = new ApplicationContext();
		var repo = new Repository(context);
		using var factory = new CEFactory(repo);
		repo.FactoryRegistration(factory);
		var company = repo.AddCompany("Удаляемая компания");

		repo.RemoveCompany(company!);

		Assert.Empty(context.Companies);
	}

	[Theory]
	[InlineData(null)]
	[InlineData("")]
	[InlineData("   ")]
	public void CompanyConstructor_InvalidName_ThrowsArgumentException(string? invalidName)
	{
		Assert.Throws<ArgumentException>(() => new Company(invalidName!, 1));
	}
}