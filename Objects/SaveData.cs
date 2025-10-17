namespace csproject;

public class SaveData
{
    public required string HiddenWord { get; set; }
    public required char[] Guesses { get; set; }
    public required char[] WrongGuesses { get; set; }
    
}