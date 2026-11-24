using System;

namespace BankObjektowe
{
    internal class KontoBankowe
    {
        private decimal saldo;
        private string nrKonta;
        private decimal[] historiaWplat = new decimal[100];
        private int liczbaWplat;

        public KontoBankowe(string nrKonta)
        {
            this.nrKonta = nrKonta;
            saldo = 0;
            liczbaWplat = 0;
        }

        public decimal Saldo
        {
            get { return saldo; }
        }

        public string NrKonta
        {
            get { return nrKonta; }
        }

        public bool Wplac(decimal kwota)
        {
            if (kwota <= 0)
            {
                return false;
            }

            saldo += kwota;

            if (liczbaWplat < historiaWplat.Length)
            {
                historiaWplat[liczbaWplat] = kwota;
                liczbaWplat++;
            }

            return true;
        }

        public bool Wyplac(decimal kwota)
        {
            if (kwota <= 0 || kwota > saldo)
            {
                return false;
            }

            saldo -= kwota;
            return true;
        }

        public void PokazHistorie()
        {
            Console.WriteLine("Historia wpłat:");

            for (int i = 0; i < liczbaWplat; i++)
            {
                Console.WriteLine($"{i + 1}. {historiaWplat[i]} zł");
            }
        }

        public void PokazSaldo()
        {
            Console.WriteLine($"Konto {nrKonta}: {saldo} zł");
        }
    }
}