using System;
using System.Collections.Generic;
using Observer;

public class Zamowienie : IObiektObserwowany
{
    private List<IObserwator> obserwatorzy = new List<IObserwator>();

    public string Status { get; private set; }

    public void DodajObserwatora(IObserwator obserwator)
    {
        obserwatorzy.Add(obserwator);
    }

    public void UsunObserwatora(IObserwator obserwator)
    {
        obserwatorzy.Remove(obserwator);
    }

    public void PowiadomObserwatorow()
    {
        foreach (var o in obserwatorzy)
        {
            o.Aktualizuj(Status);
        }
    }

    public void ZmienStatus(string nowyStatus)
    {
        Status = nowyStatus;
        Console.WriteLine($"\nStatus zmieniony na: {Status}");
        PowiadomObserwatorow();
    }
}