namespace csproject;

/*
    En klass för huvudmenyn.
*/

public class Menu : KeyInput
{
    private List<MenuItem> _items = []; // Menyalternativ.
    private int _focusedIndex = 0;      // Vilket alternativ som är i fokus.
    private Save? _save = null;         // Håller reda på save.
    public bool Exit { get; set; } = false; // Om programmet ska stängas eller inte.

    // En enum för att underlätta vad siffrorna betyder.
    private enum MenuOption
    {
        Play = 0, List = 1, Exit = 2
    }

    public Menu(List<MenuItem> items, Save save)
    {
        _items = items;
        _save = save; // Kunde nog ha skapats här istället för att ta emot från Program.cs.

        Write(_items, _focusedIndex);
    }

    public void KeyboardInput()
    {
        ConsoleKeyInfo keyInfo = Console.ReadKey(true);
        Navigate(keyInfo.Key);
    }

    // Navigering.
    private void Navigate(ConsoleKey key)
    {
        switch (key)
        {
            case ConsoleKey.UpArrow:
                _focusedIndex = (_focusedIndex - 1 + _items.Count()) % _items.Count();
                break;
            case ConsoleKey.DownArrow:
                _focusedIndex = (_focusedIndex + 1) % _items.Count();
                break;
            case ConsoleKey.Enter:
                Enter(_focusedIndex);
                break;
            default:
                Console.WriteLine($"Knappen {key} har ingen funktion.");
                break;
        }

        Write(_items, _focusedIndex);
    }

    // Vad som händer när användaren klickar enter i huvudmenyn.
    private void Enter(int index)
    {
        Console.Clear();
        MenuOption option = (MenuOption)_items[index].ID; // Konverterar till enum-typen MenuOption.
        switch (option)
        {
            case MenuOption.Play:

                if (_save != null)
                {
                    _save.Cancel = false;
                    _save.FocusedIndex = 0;
                    do
                    {
                        _save.KeyboardInput();
                    } while (!_save.Cancel);
                }
                break;
            case MenuOption.List:
                WordList wordList = new();
                do
                {
                    wordList.Write();
                    wordList.KeyboardInput();
                } while (wordList.OnWordList);

                // string? text = Console.ReadLine();
                break;
            case MenuOption.Exit:
                Exit = true;
                break;
            default:
                break;
        }
    }

    // Skriver ut huvudmenyn.
    private static void Write(List<MenuItem> items, int index)
    {
        Console.Clear();
        Console.WriteLine($"{new string(' ', 6)}Huvudmeny\n");
        for (int i = 0; i < items.Count(); i++)
        {
            Console.ForegroundColor = ConsoleColor.White;
            if (i == index)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"+{new string('-', 20)}+");
                int leftSpace = (20 - items[i].Title.Length) / 2;
                int rightSpace = 20 - items[i].Title.Length - leftSpace;
                Console.WriteLine($"|{new string(' ', leftSpace)}{items[i].Title}{new string(' ', rightSpace)}|", Console.ForegroundColor);
                Console.WriteLine($"+{new string('-', 20)}+");
            }
            else
            {
                Console.WriteLine($"+{new string('-', 20)}+");
                int leftSpace = (20 - items[i].Title.Length) / 2;
                int rightSpace = 20 - items[i].Title.Length - leftSpace;
                Console.WriteLine($"|{new string(' ', leftSpace)}{items[i].Title}{new string(' ', rightSpace)}|");
                Console.WriteLine($"+{new string('-', 20)}+");
            }
        }
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.WriteLine(string.Empty);
        Console.WriteLine("Navigera med upp och ned pil, samt enter för att välja.");
        Console.ResetColor();
    }
}