namespace Ilona_kolokwium
{
    public class Prezent
    {
        public string Imie { get; set; }
        public string Nazwa { get; set; }
        public decimal Cena { get; set; }

        public Prezent(string imie, string nazwa, decimal cena)
        {
            Imie = imie;
            Nazwa = nazwa;
            Cena = cena;
        }
    }
}
