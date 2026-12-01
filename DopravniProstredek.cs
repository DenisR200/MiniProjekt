namespace PujcovnaJizdnichKol
{
    public abstract class DopravniProstredek : IVypujcitelne
    {
        private bool _jeVypujceny;
        public string Nazev { get; set; }
        public bool JeVypujceny => _jeVypujceny;

        protected DopravniProstredek(string nazev)
        {
            Nazev = nazev;
            _jeVypujceny = false;
        }

        public virtual bool Vypujcit()
        {
            if (_jeVypujceny)
            {
                return false; // Dopravní prostředek je již vypůjčen
            }

            _jeVypujceny = true;
            return true; // Úspěšně vypůjčeno
        }

        public virtual bool Vratit()
        {
            if (!_jeVypujceny)
            {
                return false; // Dopravní prostředek nebyl vypůjčen
            }

            _jeVypujceny = false;
            return true; // Úspěšně vráceno
        }

        public abstract decimal SpocitejCenu(int pocetHodin);
        {
            Nazev = nazev;
            CenaZaHodinu = cenaZaHodinu;
        }
    }
}