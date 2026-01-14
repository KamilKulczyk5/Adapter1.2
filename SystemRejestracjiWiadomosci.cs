namespace AdapterLoggingExample
{
    public class SystemRejestracjiWiadomosci
    {
        private readonly IStaraBibliotekaRejestrowania logger;

        public SystemRejestracjiWiadomosci(IStaraBibliotekaRejestrowania logger)
        {
            this.logger = logger;
        }

        public void WyslijWiadomosc(string wiadomosc)
        {
            logger.ZarejestrujWiadomosc(wiadomosc);
        }
    }
}
