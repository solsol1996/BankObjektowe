using System;

namespace BankObjektowe
{
    internal class Bankomat
    {
        private int[] pojemnik = new int[Automat.Nominaly.Length];

        public void ZaladujMonety(decimal nominal, int ilosc)
        {
            int indeks = Array.IndexOf(Automat.Nominaly, nominal);

            if (indeks == -1)
            {
                Console.WriteLine($"Bankomat nie obsługuje nominału {nominal} zł");
                return;
            }

            if (ilosc <= 0)
            {
                Console.WriteLine("Liczba monet musi być większa od zera.");
                return;
            }

            pojemnik[indeks] += ilosc;
            Console.WriteLine($"Załadowano {ilosc} monet po {nominal} zł");
        }

        public void Wyplac(KontoBankowe konto, decimal kwota)
        {
            if (kwota <= 0)
            {
                Console.WriteLine("Kwota wypłaty musi być większa od zera.");
                return;
            }

            if (kwota > konto.Saldo)
            {
                Console.WriteLine("Odmowa: brak wystarczających środków na koncie.");
                return;
            }

            int kwotaWGroszach = (int)(kwota * 100);
            int[] nominalyWGroszach = new int[Automat.Nominaly.Length];
            int[] monetyDoWydania = new int[pojemnik.Length];

            for (int i = 0; i < Automat.Nominaly.Length; i++)
            {
                nominalyWGroszach[i] = (int)(Automat.Nominaly[i] * 100);
            }

            if (!ZnajdzMonety(Automat.Nominaly.Length - 1, kwotaWGroszach, nominalyWGroszach, monetyDoWydania))
            {
                Console.WriteLine("Odmowa: bankomat nie może wydać dokładnej kwoty.");
                return;
            }

            if (!konto.Wyplac(kwota))
            {
                Console.WriteLine("Odmowa: wypłata z konta nie powiodła się.");
                return;
            }

            for (int i = 0; i < pojemnik.Length; i++)
            {
                pojemnik[i] -= monetyDoWydania[i];
            }

            Console.WriteLine($"Wypłacono {kwota} zł");

            for (int i = Automat.Nominaly.Length - 1; i >= 0; i--)
            {
                if (monetyDoWydania[i] > 0)
                {
                    Console.WriteLine($"{Automat.Nominaly[i]} zł: {monetyDoWydania[i]} szt.");
                }
            }
        }

        private bool ZnajdzMonety(int indeks, int pozostalaKwota, int[] nominalyWGroszach, int[] monetyDoWydania)
        {
            if (pozostalaKwota == 0)
            {
                return true;
            }

            if (indeks < 0 || pozostalaKwota < 0)
            {
                return false;
            }

            int maksymalnaLiczba = Math.Min(pojemnik[indeks], pozostalaKwota / nominalyWGroszach[indeks]);

            for (int liczba = maksymalnaLiczba; liczba >= 0; liczba--)
            {
                monetyDoWydania[indeks] = liczba;

                if (ZnajdzMonety(indeks - 1, pozostalaKwota - liczba * nominalyWGroszach[indeks], nominalyWGroszach, monetyDoWydania))
                {
                    return true;
                }
            }

            monetyDoWydania[indeks] = 0;
            return false;
        }

        public void PokazStan()
        {
            decimal suma = 0;

            Console.WriteLine("Monety w bankomacie:");

            for (int i = 0; i < pojemnik.Length; i++)
            {
                Console.WriteLine($"{Automat.Nominaly[i]} zł: {pojemnik[i]} szt.");
                suma += pojemnik[i] * Automat.Nominaly[i];
            }

            Console.WriteLine($"Łącznie: {suma} zł");
        }
    }
}