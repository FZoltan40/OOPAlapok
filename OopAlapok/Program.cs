using System;

namespace OopAlapok
{
    class Szemely
    {
        private string nev;
        private int kor;

        public Szemely(string Nev)
        {
            nev = Nev;

        }

        public int Kor
        {
            get { return kor; }
            set
            {
                if (value > 0)
                {
                    kor = value;
                }

            }
        }

        public string Kiir()
        {
            return $"A tanulo neve {nev}";
        }

    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Szemely tanulo = new Szemely("Kiss Péter");
            Console.WriteLine(tanulo.Kiir());
            tanulo.Kor = -2;
            Console.WriteLine(tanulo.Kor);

            //Console.WriteLine(tanulo);
            //Console.WriteLine(tanulo.kor);
        }
    }
}
