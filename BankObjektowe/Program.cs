using System;

namespace BankObjektowe
{
    internal class Program
    {
        static void Main(string[] args)
        {
            KontoBankowe konto = new KontoBankowe("123456");
            Wplatomat wplatomat = new Wplatomat();
            Bankomat bankomat = new Bankomat();

            // wpłaty
            wplatomat.WrzucMonety(konto, "5 2 0,5 1 5 5 2 0,2 0,1");
            konto.PokazSaldo();

            // ładowanie bankomatu
            bankomat.ZaladujMonety(5m, 5);
            bankomat.ZaladujMonety(2m, 5);
            bankomat.ZaladujMonety(1m, 5);
            bankomat.ZaladujMonety(0.5m, 5);

            // wypłaty
            bankomat.Wyplac(konto, 7.5m);
            bankomat.Wyplac(konto, 100m);
            bankomat.Wyplac(konto, 3.3m);

            // za dużo monet
            bankomat.ZaladujMonety(5m, 4);

            // na końcu
            wplatomat.PokazMonety();
            bankomat.PokazMonety();
            konto.PokazHistorie();
        }
    }
}