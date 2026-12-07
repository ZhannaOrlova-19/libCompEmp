namespace CEConsole;

public class Program
{
	public static void Main()
	{
		Console.OutputEncoding = System.Text.Encoding.UTF8;

		using var app = new AppContextInitializer();
		var menu = new Menu(app);

		menu.Run();
	}
}
