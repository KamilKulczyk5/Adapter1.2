using System;

namespace AdapterLoggingExample
{
    class Program
    {
        static void Main(string[] args)
        {
            var nowaBiblioteka = new NowaBibliotekaRejestrowania();
            var adapter = new AdapterRejestrowania(nowaBiblioteka);

            var system = new SystemRejestracjiWiadomosci(adapter);

            system.WyslijWiadomosc("Pierwsza wiadomość");
            system.WyslijWiadomosc("Druga wiadomość");

            Console.ReadLine();
        }
    }
}
