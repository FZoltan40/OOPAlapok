using System;
using System.Collections.Generic;

namespace OopAlapok
{
    public class Bankszamla
    {
        private uint egyenleg;

        public void Betesz()
        {

        }

        public void Kivesz()
        {

        }
    }

    public class Hallgato : Szemely
    {
        private string neptunkod;

        public string NeptunKod
        {

            get { return neptunkod; }
            set
            {
                if (value.Length <= 6)
                {
                    neptunkod = value;
                }

            }
        }



    }

    public class Dolgozo : Szemely
    {
        private int Ber;

        public override void Kiir()
        {
            Console.WriteLine("Én egy dolgozó vagyok.");
        }
    }
    public class Szemely
    {
        protected string nev;
        private int kor;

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

        public string Nev
        {
            get { return nev; }
            set { nev = value; }
        }


        public override string ToString()
        {
            return $"A tanulo neve {nev} életkora {kor}";
        }

        public virtual void Kiir()
        {
            Console.WriteLine("Én egy hallagató vagyok.");
        }

    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Szemely tanulo = new Szemely();
            tanulo.Nev = "Kiss péter";
            tanulo.Kor = 34;

            Console.WriteLine(tanulo);

            List<Hallgato> nevsor = new List<Hallgato>();

            for (int i = 0; i < 3; i++)
            {
                Hallgato h1 = new Hallgato();
                Console.Write($"Kérem {i + 1}. nevet:");
                h1.Nev = Console.ReadLine();
                Console.Write($"Kérem {i + 1}. életkort:");
                h1.Kor = int.Parse(Console.ReadLine());
                nevsor.Add(h1);
            }

            foreach (var item in nevsor)
            {
                Console.WriteLine(item.Nev);
            }

            Hallgato h2 = new Hallgato();
            h2.Kiir();
            Dolgozo d2 = new Dolgozo();
            d2.Kiir();

        }
    }
}
