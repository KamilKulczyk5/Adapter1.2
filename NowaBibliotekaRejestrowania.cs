using System;

namespace AdapterLoggingExample
{
    public class NowaBibliotekaRejestrowania
    {
        public void LogujWiadomosc(string wiadomosc)
        {
            Console.WriteLine($"[NOWA BIBLIOTEKA] {wiadomosc}");
        }
    }
}
