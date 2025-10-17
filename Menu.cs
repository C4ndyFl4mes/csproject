namespace csproject;

public class Menu : KeyInput
{
    private List<MenuItem> _items = [];
    private int _focusedIndex = 0;
    private Save? _save = null;
    public bool Exit { get; set; } = false;

    // En enum för att underlätta vad siffrorna betyder.
    private enum MenuOption
    {
        Continue = 0, New = 1, List = 2, Exit = 3
    }

    public Menu(List<MenuItem> items, Save save)
    {
        _items = items;
        _save = save;

        Write(_items, _focusedIndex);
    }

    public void KeyboardInput()
    {
        ConsoleKeyInfo keyInfo = Console.ReadKey(true);
        Navigate(keyInfo.Key);
    }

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

    private void Enter(int index)
    {
        Console.Clear();
        MenuOption option = (MenuOption)_items[index].ID; // Konverterar till enum-typen MenuOption.
        switch (option)
        {
            case MenuOption.Continue:
                // Console.WriteLine("Fortsätt!");
                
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
            case MenuOption.New:
                Console.WriteLine("Nytt Spel!");
                break;
            case MenuOption.List:
                WordList wordList = new();
                wordList.Write();
                string? text = Console.ReadLine();
                break;
            case MenuOption.Exit:
                Exit = true;
                break;
            default:
                break;
        }
    }

    private static void Write(List<MenuItem> items, int index)
    {
        Console.Clear();
        for (int i = 0; i < items.Count(); i++)
        {
            Console.ForegroundColor = ConsoleColor.White;
            if (i == index)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"{items[i].Title}", Console.ForegroundColor);
            }
            else
            {
                Console.WriteLine(items[i].Title);
            }
        }
    }
}