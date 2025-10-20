namespace csproject;

/*
    En klass som definierar speldata.
*/

public class SaveData
{
    public required string HiddenWord { get; set; }         // Det gömda ordet.
    public required List<char> Guesses { get; set; }        // Gissade bokstäver.
    public required List<char> WrongGuesses { get; set; }   // Bokstäver som gissades fel.

}