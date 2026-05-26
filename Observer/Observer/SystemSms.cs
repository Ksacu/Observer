using System;
using Observer;

public class SystemSms : IObserwator
{
    public void Aktualizuj(string status)
    {
        Console.WriteLine($"SMS: {status}");
    }
}