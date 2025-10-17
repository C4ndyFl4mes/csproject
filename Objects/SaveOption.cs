namespace csproject;

public class SaveOption
{
    public required int ID { get; set; }
    public required string Name { get; set; }
    public required SaveData? Data { get; set; } = null;
    public required string? DateTime { get; set; } = null;
}