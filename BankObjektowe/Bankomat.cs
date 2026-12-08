using System;

namespace BankObjektowe
{
    internal class Bankomat : Automat
    {
        protected override string Nazwa => "Bankomat";

        public Bankomat()
        {
            Pojemnosc = new int[] { 5, 5, 5, 5, 5, 5 };
        }

        public void ZaladujMonety(decimal nominal, int ilosc)
        {
            int indeks = Array.IndexOf(Nominaly, nominal);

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

            int zaladowane = 0;

            for (int i = 0; i < ilosc; i++)
            {
                if (!CzyJestMiejsce(indeks))
                {
                    break;
                }

                Pojemnik[indeks]++;
                zaladowane++;
            }

            Console.WriteLine($"Załadowano {zaladowane} monet po {nominal} zł");

            int niezmieszczone = ilosc - zaladowane;

            if (niezmieszczone > 0)
            {
                Console.WriteLine($"Nie zmieściło się {niezmieszczone} monet po {nominal} zł");
            }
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
            int[] nominalyWGroszach = new int[Nominaly.Length];
            int[] monetyDoWydania = new int[Pojemnik.Length];

            for (int i = 0; i < Nominaly.Length; i++)
            {
                nominalyWGroszach[i] = (int)(Nominaly[i] * 100);
            }

            if (!ZnajdzMonety(Nominaly.Length - 1, kwotaWGroszach, nominalyWGroszach, monetyDoWydania))
            {
                Console.WriteLine("Odmowa: bankomat nie może wydać dokładnej kwoty.");
                return;
            }

            if (!konto.Wyplac(kwota))
            {
                Console.WriteLine("Odmowa: wypłata z konta nie powiodła się.");
                return;
            }

            for (int i = 0; i < Pojemnik.Length; i++)
            {
                Pojemnik[i] -= monetyDoWydania[i];
            }

            Console.WriteLine($"Wypłacono {kwota} zł");

            for (int i = Nominaly.Length - 1; i >= 0; i--)
            {
                if (monetyDoWydania[i] > 0)
                {
                    Console.WriteLine($"{Nominaly[i]} zł: {monetyDoWydania[i]} szt.");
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

            int maksymalnaLiczba = Math.Min(Pojemnik[indeks], pozostalaKwota / nominalyWGroszach[indeks]);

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
    }
}