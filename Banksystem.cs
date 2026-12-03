namespace SimpleBankingSystem
{
    class Bank
    {
        private static decimal saldo;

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
                        IndsaetPenge();
                        break;
                    case "2":
                        HaevPenge();
                        break;
                    case "3":
                        KontoOplysninger();
                        break;
                    case "4":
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
            Console.WriteLine("4. Afslut");
            Console.Write("Vælg en handling: ");
        }

        static void IndsaetPenge()
        {
            Console.Write("Indtast beløb: ");
            decimal beloeb;

            if (!decimal.TryParse(Console.ReadLine(), out beloeb) || beloeb <= 0)
            {
                Console.WriteLine("Beløbet skal være et positivt tal.");
                return;
            }

            saldo += beloeb;
            Console.WriteLine($"Indsat: {beloeb:C}. Ny saldo: {saldo:C}");
        }

        static void HaevPenge()
        {
            Console.Write("Indtast beløb: ");
            decimal beloeb;

            if (!decimal.TryParse(Console.ReadLine(), out beloeb) || beloeb <= 0)
            {
                Console.WriteLine("Beløbet skal være et positivt tal.");
                return;
            }

            if (beloeb > saldo)
            {
                Console.WriteLine("Der er ikke penge nok på kontoen.");
                return;
            }

            saldo -= beloeb;
            Console.WriteLine($"Hævning: {beloeb:C}. Ny saldo: {saldo:C}");
        }

        static void KontoOplysninger()
        {
            Console.WriteLine($"Saldo: {saldo:C}");
        }
    }
}
