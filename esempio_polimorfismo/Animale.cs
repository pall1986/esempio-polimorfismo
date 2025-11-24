namespace mammiferi{
    public abstract class Animale
{
    public abstract void Verso();
}

public class Cane : Animale
{
    public override void Verso()
    {
        Console.WriteLine("Il cane dice: Bau!");
    }
}

public class Gatto : Animale
{
    public override void Verso()
    {
        Console.WriteLine("Il gatto dice: Miao!");
    }
}


}