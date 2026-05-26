using System;

class Program
{
    static void Main()
    {
        Zamowienie zamowienie = new Zamowienie();

        Klient klient = new Klient();
        Magazyn magazyn = new Magazyn();
        DzialFaktur faktury = new DzialFaktur();
        SystemSms sms = new SystemSms();

        zamowienie.DodajObserwatora(klient);
        zamowienie.DodajObserwatora(magazyn);
        zamowienie.DodajObserwatora(faktury);
        zamowienie.DodajObserwatora(sms);

        zamowienie.ZmienStatus("Nowe");
        zamowienie.ZmienStatus("Wysłane");

        zamowienie.UsunObserwatora(magazyn);

        zamowienie.ZmienStatus("Dostarczone");

        Console.ReadKey();
    }
}