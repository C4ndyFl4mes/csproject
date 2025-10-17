namespace csproject;

public class Game : KeyInput
{
    private SaveData _data;
    private List<HangingMan> _states = [];
    private bool _playing = true;

    private char[] _hiddenWordChars = [];
    private char[] _solvingChars = [];
    private char[] _guessesChars = [];

    public Game(SaveData data)
    {
        _data = data;
        _states = FileReader.GetList<HangingMan>(@"hangingman.json");

        _hiddenWordChars = _data.HiddenWord.ToUpper().ToArray();
        _solvingChars = new string('_', _hiddenWordChars.Length).ToCharArray();
        _guessesChars = _data.Guesses;

        if (_data.Guesses.Length == 0)
        {
            Write(_states, _solvingChars, _data);
        }
        else
        {
            Guess();
        }
    }

    public void Run()
    {
        do
        {
            KeyboardInput();
        } while (_playing);
    }

    public void KeyboardInput()
    {
        ConsoleKeyInfo keyInfo = Console.ReadKey(true);
        switch (keyInfo.Key)
        {
            case ConsoleKey.Escape:
                Save save = new() { FocusedIndex = 0, Cancel = false, GameRunning = true };
                do
                {
                    save.KeyboardInput();
                } while (!save.Cancel);
                Write(_states, _solvingChars, _data);
                break;
            default:
                char g = keyInfo.Key.ToString()[0];
                // Console.WriteLine(g);
                // Lägga till gissning i slutet.
                Console.WriteLine(_data.Guesses.Last());
                Guess();
                break;
        }

    }

    private void Guess()
    {
        // if (!_data.Guesses.All(guess => guess.Equals(g)))
        // {
        // _data.Guesses.Append(g);
        

        for (int i = 0; i < _data.Guesses.Length; i++)
        {
            // Console.WriteLine()
            for (int j = 0; j < _hiddenWordChars.Length; j++)
            {
                if (_data.Guesses[i].Equals(_hiddenWordChars[j]))
                {
                 
                    _solvingChars[j] = _data.Guesses[i];
                    
                }
            }
        }
        Write(_states, _solvingChars, _data);
        // }

    }
    private static void Write(List<HangingMan> states, char[] solvingChars, SaveData data)
    {
        HangingMan? man = states.Find(state => state.Progression == data.WrongGuesses.Length);
        if (man != null)
        {
            foreach (string line in man.Lines)
            {
                Console.WriteLine(line);
            }
        }
        Console.WriteLine(new string('-', 20));

        foreach (char c in solvingChars)
        {
            Console.Write("{0, -2}", c);
        }
        Console.WriteLine("");
    }
}