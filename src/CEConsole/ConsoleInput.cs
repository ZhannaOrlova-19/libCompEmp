namespace CEConsole;

public static class ConsoleInput
{
	public static string ReadString(string prompt)
	{
		Console.Write(prompt);
		return Console.ReadLine()?.Trim() ?? string.Empty;
	}

	public static int ReadInt(string prompt)
	{
		while (true)
		{
			Console.Write(prompt);
			string input = Console.ReadLine() ?? string.Empty;

			if (int.TryParse(input, out int result))
				return result;

			ViewUtils.PrintError("Пожалуйста, введите корректное целое число.");
		}
	}
}