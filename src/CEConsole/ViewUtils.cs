using libCompEmp;

namespace CEConsole;

public static class ViewUtils
{
	public static void PrintHeader(string title)
	{
		Console.Clear();
		Console.WriteLine(new string('=', 50));
		Console.WriteLine($" {title.ToUpper()}");
		Console.WriteLine(new string('=', 50));
	}

	public static void PrintCompanies(IEnumerable<Company> companies)
	{
		var list = companies.ToList();
		if (!list.Any())
		{
			Console.WriteLine("Список компаний пуст.");
			return;
		}

		foreach (var company in list)
		{
			Console.WriteLine($"ID: {company.Id} | Название: {company.Name} | Сотрудников: {company.Employees.Count}");
		}
	}

	public static void PrintEmployees(Company company)
	{
		if (company.Employees.Count == 0)
		{
			Console.WriteLine("У этой компании нет сотрудников.");
			return;
		}

		Console.WriteLine($"Сотрудники компании '{company.Name}':");
		foreach (var emp in company.Employees)
		{
			Console.WriteLine($"  ID: {emp.Id} | Имя: {emp.Name}");
		}
	}

	public static void PrintError(string message)
	{
		Console.ForegroundColor = ConsoleColor.Red;
		Console.WriteLine($"[ОШИБКА] {message}");
		Console.ResetColor();
	}

	public static void PrintSuccess(string message)
	{
		Console.ForegroundColor = ConsoleColor.Green;
		Console.WriteLine($"[УСПЕХ] {message}");
		Console.ResetColor();
	}
}
