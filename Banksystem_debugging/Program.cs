namespace SimpleBankingSystem; 

class Program
{
    private static decimal saldo;

    static Bankkonto[] kontos = new Bankkonto[100];
    static int kontoAntal = 0;
    static void Main()
    {
        Console.WriteLine("=================================");
        Console.WriteLine("  Welcome to Simple Bank System");
        Console.WriteLine("=================================");

        while (true)
        {

            VisMenu();

            switch (Console.ReadLine())
            {
                case "1":
                    IndsætPenge();
                    break;
                case "2":
                    HævePenge();
                    break;
                case "3":
                    FindeKontoOplysninger();
                    break;
                case "4":
                    LaveNyKonto();
                    break;
                case "5":
                    VisAlleKonti();
                    break;
                case "6":
                    CheckBeløb();
                    break;
                case "0":
                    Console.WriteLine("Tak for besøget.");
                    return;
                default:
                    Console.WriteLine("Ugyldigt valg. Skriv 1, 2, 3 eller 4.");
                    break;
            }
        }
    }



    static void VisMenu()
    {
        Console.WriteLine("\nBankforsiden");
        Console.WriteLine("1. Indsæt beløb");
        Console.WriteLine("2. Hæv penge");
        Console.WriteLine("3. Kontooplysninger");
        Console.WriteLine("4. Ny Konto");
        Console.WriteLine("5. Vis alle konti");
        Console.WriteLine("6. Check beløb");
        Console.WriteLine("0. Afslut");
        Console.Write("Vælg en handling: ");
        Console.Write("Skrive dit valg (0-6): ");

    }

    //Finder en konto ud fra konto nummer
    static Bankkonto? FindeKonto(int kontonummer)
    {
        for (int i = 0; i < kontoAntal; i++)
        {
            if (kontos[i].KontoNummer == kontonummer)
            {
                return kontos[i];
            }
        }
        return null;
    }


    static void LaveNyKonto()
    {
        if (kontoAntal >= kontos.Length)
        {
            Console.WriteLine("Max antal konti!");
            return;
        }

        Console.WriteLine("\n opret ny konto");

        Console.Write("Skrive kontoen' navn: ");
        string navn = Console.ReadLine() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(navn))
        {
            Console.WriteLine("Invalid navn! Konto blev ikke oprettet");
            return;
        }

        Console.Write("Vælge konto type (Opsparing/Lønkonto): ");
        string type = Console.ReadLine() ?? string.Empty;
        /*                if(type.ToLower() != "opsparing" || type.ToLower() != "Lønkonto")
                        {
                            Console.WriteLine("Ugyldig Konto type");
                            return;
                        } */

        Console.Write("Skrive starts beløb i konto: kr.");
        string beløbInput = Console.ReadLine() ?? string.Empty;

        if (double.TryParse(beløbInput, out double startBeløb) && startBeløb >= 0)
        {
            // Generate konto nummer
            int kontoNummer = 1000 + kontoAntal + 1;

            // Lave ny konto object
            Bankkonto nyKonto = new Bankkonto(kontoNummer, navn, startBeløb, type);

            // tilføj til array
            kontos[kontoAntal] = nyKonto;
            kontoAntal++;

            Console.WriteLine($"\n Konto lavet!");
            Console.WriteLine($" Konto nummer: {kontoNummer}");
            Console.WriteLine($" Konto navn: {navn}");
            Console.WriteLine($" Starts beløb: {startBeløb:C2}");
        }
        else
        {
            Console.WriteLine("Ugyldig beløb, Konto oprettelse blev ikke gennemført.");
        }
    }

    //Indsæt penge på den "Default" konto beløb.
    static void IndsætPenge()
    {
        Console.Write("Indtast beløb: ");
        decimal beløb;

        if (!decimal.TryParse(Console.ReadLine(), out beløb) || beløb <= 0)
        {
            Console.WriteLine("Beløbet skal være et positivt tal.");
            return;
        }

        saldo += beløb;
        Console.WriteLine($"Indsat: {beløb:C}. Ny saldo: {saldo:C}");
    }

    //Hæv fra den "Default" konto' beløb.
    static void HævePenge()
    {
        Console.Write("Indtast beløb: ");
        decimal beløb;

        if (!decimal.TryParse(Console.ReadLine(), out beløb) || beløb <= 0)
        {
            Console.WriteLine("Beløbet skal være et positivt tal.");
            return;
        }

        if (beløb > saldo)
        {
            Console.WriteLine("Der er ikke penge nok på kontoen.");
            return;
        }

        saldo -= beløb;
        Console.WriteLine($"Hævning: {beløb:C}. Ny saldo: {saldo:C}");
    }

    //Viser konto beløb ud fra konto nummer
    static void CheckBeløb()
    {
        Console.WriteLine("\n Check beløb");
        Console.Write("Skrive konto nummer: ");

        if (int.TryParse(Console.ReadLine(), out int kontoNummer))
        {
            Bankkonto? konto = FindeKonto(kontoNummer);

            if (konto != null)
            {
                Console.WriteLine($"Beløb: {konto.Beløb:C2}");
            }
            else
            {
                Console.WriteLine("Konto ikke fundet!");
            }
        }
        else
        {
            Console.WriteLine("Ugyldig konto nummer!");
        }
    }

    //Viser Konto oplysninger, bliver kaldt efter FindeKontoOplysninger();
    static public void KontoOplysninger(Bankkonto konto)
    {
        Console.WriteLine("================================");
        Console.WriteLine("\n  Konto Oplysninger");
        Console.WriteLine($"Konto Nummer: {konto.KontoNummer}");
        Console.WriteLine($"Konto Navn: {konto.KontoNavn}");
        Console.WriteLine($"Konto Type: {konto.KontoType}");
        Console.WriteLine($"beløb: {konto.Beløb:C}");
        Console.WriteLine("=================================");
    }

    //Finder en konto efter konto nummer, checker om det er et gyldigt input
    static void FindeKontoOplysninger()
    {
        Console.WriteLine("\n Konto oplysninger");
        Console.Write("Skrive konto nummer: ");

        if (int.TryParse(Console.ReadLine(), out int kontoNummer))
        {
            Bankkonto? fundetKonto = FindeKonto(kontoNummer);

            if (fundetKonto != null)
            {
                KontoOplysninger(fundetKonto);
            }
            else
            {
                Console.WriteLine("Konto ikke fundet!");
            }
        }
        else
        {
            Console.WriteLine("Ugyldig konto nummer!");
        }
    }

    //Viser alle lavet Konti, deres konto nummer, navn, type og beløb.
    static void VisAlleKonti()
    {
        Console.WriteLine("\n Alle konti");

        if (kontoAntal == 0)
        {
            Console.WriteLine("Ingen konto fundet!");
            return;
        }

        Console.WriteLine($"{"konto#",-10} {"Navn",-20} {"Type",-10} {"Beløb",-10}");
        Console.WriteLine(new string('-', 50));

        for (int i = 0; i < kontoAntal; i++)
        {
            Bankkonto konto = kontos[i];
            Console.WriteLine($"{konto.KontoNummer,-10} {konto.KontoNavn,-20} {konto.KontoType,-10} {konto.Beløb,-10:C2}");
        }
    }
}


