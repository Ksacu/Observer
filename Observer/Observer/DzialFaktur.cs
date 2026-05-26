using System;
using Observer;

public class DzialFaktur : IObserwator
{
    public void Aktualizuj(string status)
    {
        Console.WriteLine($"Faktury: {status}");
    }
}