namespace csproject;

class Program
{
    static void Main(string[] args)
    {
        Console.Clear();
        ConsoleColor defaultFGColor = Console.ForegroundColor;
        Save save = new();

        Menu menu = new([new MenuItem { ID = 1, Title = "Nytt Spel" }, new MenuItem { ID = 2, Title = "Ordlista" }, new MenuItem { ID = 3, Title = "Avsluta" }], save);
        if (save.Exists())
        {
            menu = new([new MenuItem { ID = 0, Title = "Fortsätt Spel" }, new MenuItem { ID = 1, Title = "Nytt Spel" }, new MenuItem { ID = 2, Title = "Ordlista" }, new MenuItem { ID = 3, Title = "Avsluta" }], save);
        }
        
        do
        {
            menu.KeyboardInput();
        } while (!menu.Exit);

        Console.ForegroundColor = defaultFGColor;
    }
}
