using System;
using Observer;

public class Magazyn : IObserwator
{
    public void Aktualizuj(string status)
    {
        Console.WriteLine($"Magazyn: {status}");
    }
}