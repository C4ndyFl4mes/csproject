namespace csproject;

/*
    En klass som definierar strukturen på de olika sparplatserna.
*/

public class SaveOption
{
    public required int ID { get; set; }
    public required string Name { get; set; }
    public required SaveData? Data { get; set; } = null; // Speldata.
    public required string? DateTime { get; set; } = null;
}