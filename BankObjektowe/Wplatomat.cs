using System;

namespace BankObjektowe
{
    internal class Wplatomat : Automat
    {
        protected override string Nazwa => "Wpłatomat";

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

                if (!CzyJestMiejsce(indeks))
                {
                    Console.WriteLine($"Brak miejsca na monety {wartosc} zł");
                    zwrocone++;
                    continue;
                }

                if (konto.Wplac(wartosc))
                {
                    Pojemnik[indeks]++;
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
    }
}