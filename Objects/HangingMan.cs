namespace csproject;

/*
    En klass som definierar vilket tillstånd hängningen är på.
*/

public class HangingMan
{
    public required int Progression { get; set; } // Värde 1 till 10. På 10 är gubben hängd.
    public required string[] Lines { get; set; }  // De rader som tillstånden består av.
}