using System;

namespace BankObjektowe
{
    internal class Program
    {
        static void Main(string[] args)
        {
            KontoBankowe konto = new KontoBankowe("123456");
            Automat automat = new Automat();
            Bankomat bankomat = new Bankomat();

            Console.WriteLine("=== WPŁATY ===");

            automat.WrzucMonety(konto, "5 2 0,5 1 5 5 2 0,2 0,1");

            konto.PokazSaldo();
            konto.PokazHistorie();

            Console.WriteLine();
            Console.WriteLine("=== ŁADOWANIE BANKOMATU ===");

            bankomat.ZaladujMonety(5m, 5);
            bankomat.ZaladujMonety(2m, 5);
            bankomat.ZaladujMonety(1m, 5);
            bankomat.ZaladujMonety(0.5m, 5);

            bankomat.PokazStan();

            Console.WriteLine();
            Console.WriteLine("=== WYPŁATA 7,5 ZŁ ===");

            bankomat.Wyplac(konto, 7.5m);

            Console.WriteLine();
            Console.WriteLine("=== WYPŁATA WIĘKSZA NIŻ SALDO ===");

            bankomat.Wyplac(konto, 100m);

            Console.WriteLine();
            Console.WriteLine("=== WYPŁATA NIEMOŻLIWEJ KWOTY ===");

            bankomat.Wyplac(konto, 3.3m);

            Console.WriteLine();
            Console.WriteLine("=== KOŃCOWY STAN ===");

            konto.PokazSaldo();
            bankomat.PokazStan();
            automat.PokazMonety();
            konto.PokazHistorie();
        }
    }
}