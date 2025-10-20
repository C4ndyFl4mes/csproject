namespace csproject;

/*
    Den här klassen sköter själva hänga gubbe spelet.
*/

public class Game : KeyInput
{
    private SaveData _data;                     // Speldata. HiddenWord, Guesses och WrongGuesses.
    private List<HangingMan> _states = [];      // Hänga Gubben progression.
    private bool _playing = true;               // Fortsätter spelet så länge ESC inte är nedtryckt. Användaren kan återgå till spelet direkt efter ändå.

    private char[] _hiddenWordChars = [];       // Det gömda ordet men en array av chars.
    private char[] _solvingChars = [];          // En array som visar progressionen mot att lösa det gömda ordet, innehåller endast _ från början.

    public Game(SaveData data)
    {
        _data = data;
        _states = FileReader.GetList<HangingMan>(@"hangingman.json");

        _hiddenWordChars = _data.HiddenWord.ToUpper().ToArray();
        _solvingChars = new string('_', _hiddenWordChars.Length).ToCharArray();

        Console.Clear(); // Stänga menyn.
        if (_data.Guesses.Count() != 0)
        {
            Solve();
        }

        Write(_states, _solvingChars, _data);
    }

    // Ser till att användaren kan gissa tills vederbörande avbryter.
    public void Run()
    {
        do
        {
            KeyboardInput();
        } while (_playing);
    }

    // Läser tangentbordsknappar.
    public void KeyboardInput()
    {
        ConsoleKeyInfo keyInfo = Console.ReadKey(true);
        switch (keyInfo.Key)
        {
            case ConsoleKey.Escape:
                _playing = false;
                break;
            default:
                char g = keyInfo.KeyChar.ToString().ToUpper().ToCharArray()[0];
                Console.Clear();
                // Ser till att knappen som är tryckt ned är en bokstav.
                if (char.IsLetter(g))
                {
                    // Ser till att användaren har varken löst ordet eller förlorat.
                    if (_data.WrongGuesses.Count() != 10 && _solvingChars.Contains('_'))
                    {
                        // Ser till att användaren inte gissar samma bokstav fler gånger.
                        if (!_data.Guesses.Contains(g))
                        {
                            _data.Guesses.Add(g);
                            // Om det gömda ordet har bokstaven, anropas Solve(). Annars läggs den in i fel gissningar.
                            if (_hiddenWordChars.Contains(g))
                            {
                                Solve();
                            }
                            else
                            {
                                _data.WrongGuesses.Add(g);
                            }
                        }
                        else
                        {
                            Console.WriteLine($"Du har redan gissat på {g}!");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Du kan inte längre gissa! ESC för att avsluta!");
                    }
                }
                else
                {
                    Console.WriteLine("Endast bokstäver är tillåtna!");
                }
                break;
        }
        Write(_states, _solvingChars, _data);
    }

    // Löser det gömda ordet. Om gissningar innehåller bokstäver av det gömda ordet läggs de på plats.
    private void Solve()
    {
        for (int i = 0; i < _data.Guesses.Count(); i++)
        {
            for (int j = 0; j < _hiddenWordChars.Length; j++)
            {
                if (_data.Guesses[i].Equals(_hiddenWordChars[j]))
                {
                    _solvingChars[j] = _data.Guesses[i];
                }
            }
        }
    }

    // Skriver ut spelet.
    private static void Write(List<HangingMan> states, char[] solvingChars, SaveData data)
    {
        HangingMan? man = states.Find(state => state.Progression == data.WrongGuesses.Count()); // Tar vilket tillstånd hängningen är i.

        Console.WriteLine("Hänga Gubbe");
        Console.WriteLine(new string('-', 20));
        int leftSpace = 5;
        if (man != null)
        {
            // Skriver ut hänga gubben.
            foreach (string line in man.Lines)
            {
                Console.WriteLine($"{new string(' ', leftSpace)}{line}");
            }
            if (man.Progression == 10)
            {
                Console.WriteLine("GAME OVER");
            }
            else if (!solvingChars.Contains('_'))
            {
                Console.WriteLine("FINNISH");
            }
        }
        else
        {
            // Skriver tomma rader istället för hänga gubben då det inte finns några fel än.
            if (data.WrongGuesses.Count() == 0)
            {
                for (int i = 0; i < 3; i++)
                {
                    Console.WriteLine("\n");
                }
            }
        }

        // Skriver ut 20 stycken '-' och därefter en progression som visar ur långt det är kvar till GAME OVER.
        Console.WriteLine($"{new string('-', 20)} ({(man != null ? man.Progression : 0)}/10)");

        foreach (char c in solvingChars)
        {
            Console.Write("{0, -2}", c);
        }
        Console.WriteLine("\n");
        Console.WriteLine("Fel:");
        foreach (char c in data.WrongGuesses)
        {
            Console.Write("{0, -2}", c);
        }
        Console.WriteLine("\n");
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.WriteLine("Gissa genom att klicka en knapp A-Ö.");
        Console.WriteLine("ESC -> avbryt");
        Console.ResetColor();
    }
}