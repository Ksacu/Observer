using System;
using Observer;

public class Klient : IObserwator
{
    public void Aktualizuj(string status)
    {
        Console.WriteLine($"Klient: {status}");
    }
}