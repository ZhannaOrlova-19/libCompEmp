namespace libCompEmp;

public class CEFactory : IDisposable
{
	private readonly Repository _repository;
	private bool _isDisposed;

	public CEFactory(Repository repository)
	{
		_repository = repository ?? throw new ArgumentNullException(nameof(repository));
	}

	public Company CreateCompany(string companyName)
	{
		ThrowIfDisposed();

		var context = _repository.Context;
		int newId = context.Companies.Count == 0 ? 1 : context.Companies.Max(c => c.Id) + 1;

		var company = new Company(companyName, newId);
		context.Companies.Add(company);

		return company;
	}

	public Employee? CreateEmployee(string employeeName, int companyId)
	{
		ThrowIfDisposed();

		var company = _repository.Context.Companies.FirstOrDefault(c => c.Id == companyId);
		if (company == null) return null;

		return CreateEmployee(employeeName, company);
	}

	public Employee? CreateEmployee(string employeeName, Company company)
	{
		ThrowIfDisposed();

		if (company == null) return null;

		int newId = company.Employees.Count == 0 ? 1 : company.Employees.Max(e => e.Id) + 1;

		var employee = new Employee(employeeName, newId, company);

		company.Employees.Add(employee);
		return employee;
	}

	public void Dispose()
	{
		if (_isDisposed) return;
		_isDisposed = true;
		GC.SuppressFinalize(this);
	}

	private void ThrowIfDisposed()
	{
		if (_isDisposed)
			throw new ObjectDisposedException(nameof(CEFactory));
	}
}