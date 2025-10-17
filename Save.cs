

namespace csproject;

public class Save : KeyInput
{

    private List<SaveOption> _saveOptions = [];
    // private int? EmptyIndex = null;
    public int FocusedIndex { get; set; } = 0;
    public bool Cancel { get; set; } = false;
    public bool GameRunning { get; set; } = false;

    public Save()
    {
        _saveOptions = FileReader.GetList<SaveOption>(@"saves.json");
    }

    public void KeyboardInput()
    {
        Write(_saveOptions, FocusedIndex, GameRunning);
        ConsoleKeyInfo keyInfo = Console.ReadKey(true);
        Navigate(keyInfo.Key);
    }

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
            case ConsoleKey.Escape:
                Cancel = true;
                break;
            default:
                Console.WriteLine($"Knappen {key} har ingen funktion.");
                break;
        }
        Write(_saveOptions, FocusedIndex, GameRunning);
    }

    private void Enter(int index)
    {
        SaveData? data = _saveOptions[index].Data;
        if (data != null && !GameRunning)
        {
            Game game = new(data);
            game.Run();
        }
    }

    public bool Exists()
    {
        foreach (SaveOption option in _saveOptions)
        {
            if (option.Data != null)
            {
                return true;
            }
        }
        return false;
    }



    private static void Write(List<SaveOption> saves, int index, bool gameRunning)
    {
        Console.Clear();
        if (gameRunning)
        {
            Console.WriteLine("ESC för att återgå till spelet.");
        }
        else
        {
            Console.WriteLine("ESC för att återgå till huvudmenyn.");
        }

        for (int i = 0; i < saves.Count(); i++)
        {
            Console.ForegroundColor = ConsoleColor.White;
            if (i == index)
            {
                Console.ForegroundColor = saves[i].Data != null ?
                    (gameRunning ? ConsoleColor.Red : ConsoleColor.Green) :
                    (gameRunning ? ConsoleColor.Green : ConsoleColor.Red);
                Console.WriteLine($"{saves[i].Name}", Console.ForegroundColor);
            }
            else
            {
                Console.WriteLine(saves[i].Name);
            }
        }
        Console.ForegroundColor = ConsoleColor.White;
    }




}