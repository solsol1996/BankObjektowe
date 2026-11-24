using System;

namespace BankObjektowe
{
    internal class Automat
    {
        public static decimal[] Nominaly = { 0.1m, 0.2m, 0.5m, 1m, 2m, 5m };

        private int[] iloscMonet = new int[Nominaly.Length];
        private int[] pojemnosc = { 2, 2, 2, 2, 2, 2 };

        public void WrzucMonety(KontoBankowe konto, string monety)
        {
            string[] elementy = monety.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            decimal sumaWplacona = 0;
            int przyjete = 0;
            int zwrocone = 0;

            foreach (string element in elementy)
            {
                string poprawionyElement = element.Replace('.', ',');

                if (!decimal.TryParse(poprawionyElement, out decimal wartosc))
                {
                    Console.WriteLine($"Nie rozpoznano monety: {element}");
                    zwrocone++;
                    continue;
                }

                int indeks = Array.IndexOf(Nominaly, wartosc);

                if (indeks == -1)
                {
                    Console.WriteLine($"Nieprawidłowy nominał: {wartosc} zł");
                    zwrocone++;
                    continue;
                }

                if (iloscMonet[indeks] >= pojemnosc[indeks])
                {
                    Console.WriteLine($"Brak miejsca na monety {wartosc} zł");
                    zwrocone++;
                    continue;
                }

                if (konto.Wplac(wartosc))
                {
                    iloscMonet[indeks]++;
                    sumaWplacona += wartosc;
                    przyjete++;
                }
                else
                {
                    zwrocone++;
                }
            }

            Console.WriteLine($"Przyjęto monet: {przyjete}");
            Console.WriteLine($"Zwrócono monet: {zwrocone}");
            Console.WriteLine($"Wpłacono: {sumaWplacona} zł");
        }

        public void PokazMonety()
        {
            Console.WriteLine("Monety w automacie do wpłat:");

            for (int i = 0; i < Nominaly.Length; i++)
            {
                Console.WriteLine($"{Nominaly[i]} zł: {iloscMonet[i]}/{pojemnosc[i]}");
            }
        }
    }
}