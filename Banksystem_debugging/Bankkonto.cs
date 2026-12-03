namespace SimpleBankingSystem; 

public class Bankkonto
    {



        // Private fields
        private int kontoNummer;
        private string kontoNavn;
        private double beløb;
        private string kontoType;

        // Constructor
        public Bankkonto(int kontoNum, string navn, double startBeløb, string type)
        {
            kontoNummer = kontoNum;
            kontoNavn = navn;
            beløb = startBeløb;
            kontoType = type;
        }

        // Public properties
        public int KontoNummer
        {
            get { return kontoNummer; }
        }

        public string KontoNavn
        {
            get { return kontoNavn; }
            set { kontoNavn = value; }
        }

        public double Beløb
        {
            get { return beløb; }
        }

        public string KontoType
        {
            get { return kontoType; }
        }
    }