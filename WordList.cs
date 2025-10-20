namespace csproject;

/*
    En klass för att lista ordlistan.
*/

public class WordList : KeyInput
{
    private List<string> _wordList = [];            // Ordlistan.
    public bool OnWordList { get; set; } = true;    // Visar ordlistan så länge användaren inte klickar på någon knapp.

    public WordList()
    {
        _wordList = FileReader.GetList<string>(@"words.json");
    }

    // För att återgå till huvudmenyn.
    public void KeyboardInput()
    {
        ConsoleKeyInfo keyInfo = Console.ReadKey(true);
        Console.Clear();
        OnWordList = false;
    }

    // Skriver ut ordlistan.
    public void Write()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.WriteLine("Klicka på vilken knapp som helst för att lämna ordlistan.");
        Console.WriteLine(string.Empty);
        Console.ResetColor();
        for (int i = 0; i < _wordList.Count(); i++)
        {
            if (i != 0 && i % 8 == 0)
            {
                Console.Write("\n");
            }
            Console.Write("{0, -18}", $"{_wordList[i]}");
        }
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.WriteLine(string.Empty);
        Console.WriteLine("Klicka på vilken knapp som helst för att lämna ordlistan.");
        Console.ResetColor();
    }
}