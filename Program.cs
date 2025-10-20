namespace csproject;

/*
    Programmet är skriven av Isaac Svedin 2025-10-20.
*/


class Program
{
    static void Main(string[] args)
    {
        // För att se till att knapparna Å Ä Ö fungerar. Dock fungerade det för mig utan detta, beror nog på hur det är inställt på datorn.
        Console.InputEncoding = System.Text.Encoding.UTF8;
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.Clear();
        Save save = new();
        // Deklarerar huvudmenyn med dess alternativ.
        Menu menu = new([new MenuItem { ID = 0, Title = "Spela" }, new MenuItem { ID = 1, Title = "Ordlista" }, new MenuItem { ID = 2, Title = "Avsluta" }], save);

        do
        {
            menu.KeyboardInput();
        } while (!menu.Exit);

        save.SaveGames(); // Sparar all speldata innan programmet avslutas.
        Console.ResetColor();
    }
}
