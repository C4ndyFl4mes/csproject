namespace csproject;

/*
    En klass för att hantera sparplatserna och starta spel.
*/

public class Save : KeyInput
{
    private List<SaveOption> _saveOptions = [];
    public int FocusedIndex { get; set; } = 0;
    public bool Cancel { get; set; } = false;

    public Save()
    {
        _saveOptions = FileReader.GetList<SaveOption>(@"saves.json");
    }

    public void KeyboardInput()
    {
        Write(_saveOptions, FocusedIndex);
        ConsoleKeyInfo keyInfo = Console.ReadKey(true);
        Navigate(keyInfo.Key);
    }

    // Navigera och hantera sparplatserna.
    private void Navigate(ConsoleKey key)
    {
        switch (key)
        {
            case ConsoleKey.UpArrow:
                FocusedIndex = (FocusedIndex - 1 + _saveOptions.Count()) % _saveOptions.Count();
                break;
            case ConsoleKey.DownArrow:
                FocusedIndex = (FocusedIndex + 1) % _saveOptions.Count();
                break;
            case ConsoleKey.Enter:
                Enter(FocusedIndex);
                break;
            case ConsoleKey.Backspace:
                Delete(_saveOptions[FocusedIndex].ID);
                break;
            case ConsoleKey.Spacebar:
                Space(FocusedIndex);
                break;
            case ConsoleKey.Escape:
                Cancel = true;
                break;
            default:
                // Console.WriteLine($"Knappen {key} har ingen funktion.");
                break;
        }
        Write(_saveOptions, FocusedIndex);
    }

    // Starta spel.
    private void Enter(int index)
    {
        SaveData? data = _saveOptions[index].Data;
        if (data != null)
        {
            Game game = new(data);
            game.Run();

        }
    }

    // Skapa/överskriva nytt spel
    private void Space(int index)
    {
        string? name = string.Empty;
        do
        {
            Console.Write("Namge sparplatsen (max 10 tecken): ");
            name = Console.ReadLine();

        } while (string.IsNullOrWhiteSpace(name) || name!.Length > 10);

        // Hämtar de 400 orden och sedan slumpar fram ett ord från dessa.
        List<string>? words = FileReader.GetList<string>(@"words.json");
        Random random = new Random();
        string wordRandom = words.ElementAt(random.Next(0, 401));

        // Skapar ny speldata.
        SaveData data = new() { HiddenWord = wordRandom, Guesses = [], WrongGuesses = [] };
        foreach (SaveOption option in _saveOptions)
        {
            if (option.ID == _saveOptions[index].ID)
            {
                option.Name = name;
                option.Data = data;
                option.DateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            }
        }
        // Startar spel med den nya speldatan.
        Game game = new(data);
        SaveGames();
        game.Run();
    }

    // Sparar spelplatserna.
    public void SaveGames()
    {
        FileReader.SetList(@"saves.json", _saveOptions);
    }

    // Raderar speldata från en sparplats.
    public void Delete(int? id)
    {
        foreach (SaveOption option in _saveOptions)
        {
            if (option.ID == id)
            {
                option.Name = $"Slot {id}";
                option.Data = null;
                option.DateTime = null;
                SaveGames();
                break;
            }
        }
    }

    // Skriver ut sparplatserna.
    private static void Write(List<SaveOption> saves, int index)
    {
        Console.Clear();
        Console.WriteLine($"{new string(' ', 6)}Sparmeny\n");
       
        for (int i = 0; i < saves.Count(); i++)
        {
            Console.ForegroundColor = ConsoleColor.White;
            // Olika färg beroende på om användaren fokuserar på en sparplats. Ofokuserad är vit.
            if (i == index)
            {
                Console.ForegroundColor = saves[i].Data != null ? ConsoleColor.Blue : ConsoleColor.Green; //  Om sparplatsen innehåller data är den blå, annars grön.
                Console.WriteLine($"+{new string('-', 20)}+");
                // Beräkningar för att centrera texten.
                int leftSpace = (20 - saves[i].Name.Length) / 2;
                int rightSpace = 20 - saves[i].Name.Length - leftSpace; // För att lägga till | på rätt position.
                Console.WriteLine($"|{new string(' ', leftSpace)}{saves[i].Name}{new string(' ', rightSpace)}|");
                Console.WriteLine($"+{new string('-', 20)}+");
                Console.ForegroundColor = ConsoleColor.White;
            }
            else
            {
                Console.WriteLine($"+{new string('-', 20)}+");
                int leftSpace = (20 - saves[i].Name.Length) / 2;
                int rightSpace = 20 - saves[i].Name.Length - leftSpace;
                Console.WriteLine($"|{new string(' ', leftSpace)}{saves[i].Name}{new string(' ', rightSpace)}|");
                Console.WriteLine($"+{new string('-', 20)}+");
            }
        }
        Console.WriteLine(string.Empty);
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        if (saves[index].DateTime != null)
        {
            Console.WriteLine($"Skapades: {saves[index].DateTime}");
        }
        else
        {
            Console.WriteLine($"{saves[index].Name} är tom.");
        }
        Console.WriteLine("Navigera med upp och ned pil.");
        Console.WriteLine("Enter -> köra spel | mellanslag -> nytt spel | backspace -> radera spel | ESC -> huvudmenyn");
        Console.ResetColor();
    }




}