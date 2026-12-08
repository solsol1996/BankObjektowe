using System;

namespace BankObjektowe
{
    internal abstract class Automat
    {
        public static decimal[] Nominaly = { 0.1m, 0.2m, 0.5m, 1m, 2m, 5m };

        // 1 - pojemnik na monety
        protected int[] Pojemnik = new int[Nominaly.Length];
        protected int[] Pojemnosc = { 2, 2, 2, 2, 2, 2 };

        protected abstract string Nazwa { get; }

        protected bool CzyJestMiejsce(int indeks)
        {
            return Pojemnik[indeks] < Pojemnosc[indeks];
        }

        // 2 - wypisanie monet
        public void PokazMonety()
        {
            decimal suma = 0;

            Console.WriteLine($"Monety ({Nazwa}):");

            for (int i = 0; i < Pojemnik.Length; i++)
            {
                Console.WriteLine($"{Nominaly[i]} zł: {Pojemnik[i]}/{Pojemnosc[i]}");
                suma += Pojemnik[i] * Nominaly[i];
            }

            Console.WriteLine($"Łącznie: {suma} zł");
        }
    }
}