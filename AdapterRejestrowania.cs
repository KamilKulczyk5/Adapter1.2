namespace AdapterLoggingExample
{
    public class AdapterRejestrowania : IStaraBibliotekaRejestrowania
    {
        private readonly NowaBibliotekaRejestrowania nowaBiblioteka;

        public AdapterRejestrowania(NowaBibliotekaRejestrowania nowaBiblioteka)
        {
            this.nowaBiblioteka = nowaBiblioteka;
        }

        public void ZarejestrujWiadomosc(string wiadomosc)
        {
            nowaBiblioteka.LogujWiadomosc(wiadomosc);
        }
    }
}
