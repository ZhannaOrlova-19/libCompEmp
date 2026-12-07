using libCompEmp;

namespace CEConsole;

public class Menu
{
	private readonly AppContextInitializer _app;

	public Menu(AppContextInitializer app)
	{
		_app = app;
	}

	public void Run()
	{
		while (true)
		{
			ViewUtils.PrintHeader("Главное меню");
			Console.WriteLine("1. Управление компаниями");
			Console.WriteLine("2. Управление сотрудниками");
			Console.WriteLine("3. Просмотр всех данных");
			Console.WriteLine("4. Очистить все данные");
			Console.WriteLine("0. Выход");

			int choice = ConsoleInput.ReadInt("Выберите действие: ");

			switch (choice)
			{
				case 1: CompanyMenu(); break;
				case 2: EmployeeMenu(); break;
				case 3: ViewAllData(); break;
				case 4: ClearAllData(); break;
				case 0: return;
				default: ViewUtils.PrintError("Неверный пункт меню."); break;
			}
		}
	}
	private void CompanyMenu()
	{
		while (true)
		{
			ViewUtils.PrintHeader("Управление компаниями");
			Console.WriteLine("1. Добавить компанию");
			Console.WriteLine("2. Показать все компании");
			Console.WriteLine("3. Обновить название компании");
			Console.WriteLine("4. Удалить компанию");
			Console.WriteLine("0. Назад");

			int choice = ConsoleInput.ReadInt("Выберите действие: ");

			switch (choice)
			{
				case 1: AddCompany(); break;
				case 2:
					ViewUtils.PrintCompanies(_app.Repository.GetCompanies());
					Console.WriteLine("\nНажмите любую клавишу для возврата в меню...");
					Console.ReadKey();
					break;
				case 3: UpdateCompany(); break;
				case 4: RemoveCompany(); break;
				case 0: return;
				default: ViewUtils.PrintError("Неверный пункт меню."); break;
			}
		}
	}

	private void AddCompany()
	{
		string name = ConsoleInput.ReadString("Введите название компании: ");
		var company = _app.Repository.AddCompany(name);

		if (company != null)
			ViewUtils.PrintSuccess($"Компания '{name}' успешно добавлена (ID: {company.Id}).");
		else
			ViewUtils.PrintError("Не удалось добавить компанию. Проверьте название.");
	}

	private void UpdateCompany()
	{
		int id = ConsoleInput.ReadInt("Введите ID компании для обновления: ");
		var company = _app.Repository.GetCompany(id);

		if (company == null)
		{
			ViewUtils.PrintError("Компания с таким ID не найдена.");
			return;
		}

		string newName = ConsoleInput.ReadString("Введите новое название: ");
		var updated = new Company(newName, id);
		_app.Repository.UpdateCompany(updated);

		ViewUtils.PrintSuccess("Название компании обновлено.");
	}

	private void RemoveCompany()
	{
		int id = ConsoleInput.ReadInt("Введите ID компании для удаления: ");
		var company = _app.Repository.GetCompany(id);

		if (company == null)
		{
			ViewUtils.PrintError("Компания не найдена.");
			return;
		}

		_app.Repository.RemoveCompany(company);
		ViewUtils.PrintSuccess($"Компания '{company.Name}' удалена.");
	}
	private void EmployeeMenu()
	{
		while (true)
		{
			ViewUtils.PrintHeader("Управление сотрудниками");
			Console.WriteLine("1. Добавить сотрудника");
			Console.WriteLine("2. Показать сотрудников компании");
			Console.WriteLine("3. Обновить имя сотрудника");
			Console.WriteLine("4. Удалить сотрудника");
			Console.WriteLine("0. Назад");

			int choice = ConsoleInput.ReadInt("Выберите действие: ");

			switch (choice)
			{
				case 1: AddEmployee(); break;
				case 2:
					ShowEmployees();
					Console.WriteLine("\nНажмите любую клавишу для возврата в меню...");
					Console.ReadKey();
					break;
				case 3: UpdateEmployee(); break;
				case 4: RemoveEmployee(); break;
				case 0: return;
				default: ViewUtils.PrintError("Неверный пункт меню."); break;
			}
		}
	}

	private void AddEmployee()
	{
		int companyId = ConsoleInput.ReadInt("Введите ID компании: ");
		var company = _app.Repository.GetCompany(companyId);

		if (company == null)
		{
			ViewUtils.PrintError("Компания не найдена.");
			return;
		}

		string name = ConsoleInput.ReadString("Введите имя сотрудника: ");
		var emp = _app.Repository.AddEmployee(name, company);

		if (emp != null)
			ViewUtils.PrintSuccess($"Сотрудник '{name}' добавлен в компанию '{company.Name}' (ID: {emp.Id}).");
		else
			ViewUtils.PrintError("Не удалось добавить сотрудника.");
	}

	private void ShowEmployees()
	{
		int companyId = ConsoleInput.ReadInt("Введите ID компании: ");
		var company = _app.Repository.GetCompany(companyId);

		if (company == null)
		{
			ViewUtils.PrintError("Компания не найдена.");
			return;
		}

		ViewUtils.PrintEmployees(company);
	}

	private void UpdateEmployee()
	{
		int companyId = ConsoleInput.ReadInt("Введите ID компании: ");
		var company = _app.Repository.GetCompany(companyId);
		if (company == null) { ViewUtils.PrintError("Компания не найдена."); return; }

		int empId = ConsoleInput.ReadInt("Введите ID сотрудника: ");
		var emp = _app.Repository.GetEmployee(empId, companyId);
		if (emp == null) { ViewUtils.PrintError("Сотрудник не найден."); return; }

		string newName = ConsoleInput.ReadString("Введите новое имя: ");
		var updated = new Employee(newName, empId, companyId);
		_app.Repository.UpdateEmployee(updated, company);

		ViewUtils.PrintSuccess("Имя сотрудника обновлено.");
	}

	private void RemoveEmployee()
	{
		int companyId = ConsoleInput.ReadInt("Введите ID компании: ");
		var company = _app.Repository.GetCompany(companyId);
		if (company == null) { ViewUtils.PrintError("Компания не найдена."); return; }

		int empId = ConsoleInput.ReadInt("Введите ID сотрудника: ");
		var emp = _app.Repository.GetEmployee(empId, companyId);
		if (emp == null) { ViewUtils.PrintError("Сотрудник не найден."); return; }

		_app.Repository.RemoveEmployee(emp, company);
		ViewUtils.PrintSuccess("Сотрудник удален.");
	}
	private void ViewAllData()
	{
		ViewUtils.PrintHeader("Все данные");
		var companies = _app.Repository.GetCompanies();

		if (!companies.Any())
		{
			Console.WriteLine("Данных нет.");
			return;
		}

		foreach (var company in companies)
		{
			Console.WriteLine($"\n[Компания] ID: {company.Id} | {company.Name}");
			ViewUtils.PrintEmployees(company);
		}

		Console.WriteLine("\nНажмите любую клавишу для продолжения...");
		Console.ReadKey();
	}

	private void ClearAllData()
	{
		Console.Write("Вы уверены, что хотите удалить все данные? (y/n): ");
		if (Console.ReadLine()?.ToLower() == "y")
		{
			var companies = _app.Repository.GetCompanies().ToList();
			foreach (var company in companies)
			{
				_app.Repository.RemoveCompany(company);
			}
			ViewUtils.PrintSuccess("Все данные очищены.");
		}
	}
}