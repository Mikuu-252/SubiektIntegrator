using System.Collections.Generic;

namespace SubiektIntegrator
{
    internal class ProductDto
    {
        public int Id { get; set; }
        public string Symbol { get; set; }
        public string Nazwa { get; set; }
        public string Opis { get; set; }
        public string Charakterystyka { get; set; }
        public string Grupa { get; set; }
        public List<string> Cechy { get; set; } = new List<string>();
        public string Zdjecie { get; set; }
        public decimal CenaNetto { get; set; }
        public decimal CenaBrutto { get; set; }
        public decimal StawkaVat { get; set; }
        public string Waluta { get; set; }
        public decimal StanMagazynowy { get; set; }
        public decimal Masa { get; set; }
        public decimal Objetosc { get; set; }
        public string JednostkaMiary { get; set; }
        public string Checksum { get; set; }


        public override string ToString()
        {
            return $"{Id}:[{Symbol}] {Nazwa} | Stan: {StanMagazynowy} | Cena netto: {CenaNetto:N2} {Waluta} | Cena brutto: {CenaBrutto:N2} {Waluta}";
        }

        public string withDescription()
        {
            return $"{Id}:[{Symbol}] {Nazwa} | Opis: {Opis} | Stan: {StanMagazynowy} | Cena netto: {CenaNetto:N2} {Waluta} | Cena brutto: {CenaBrutto:N2} {Waluta}";
        }

        public string fullProductInfo()
        {
            string cechy = Cechy != null && Cechy.Count > 0 ? string.Join(", ", Cechy) : "Brak cech";
            return $"{Id}:[{Symbol}] {Nazwa} | Opis: {Opis} | Charakterystyka: {Charakterystyka} | Grupa: {Grupa} | Cechy: {cechy} | Zdjęcie: {Zdjecie} | Stan: {StanMagazynowy} " +
                   $"| Cena netto: {CenaNetto:N2} {Waluta} | Cena brutto: {CenaBrutto:N2} {Waluta} | Stawka VAT: {StawkaVat:N2} % | Masa: {Masa} | Objetosc {Objetosc} | Jednostka miary: {JednostkaMiary} ";
        }
    }
}
