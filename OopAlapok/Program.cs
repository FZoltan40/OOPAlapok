using System;

namespace OopAlapok
{
    public class Bankszamla
    {
        private int egyenleg;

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
    public class Szemely
    {
        protected string nev;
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


        public override string ToString()
        {
            return $"A tanulo neve {nev} életkora {kor}";
        }

    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Szemely tanulo = new Szemely("Kiss Péter");
            tanulo.Kor = 34;

            Console.WriteLine(tanulo);

            //Console.WriteLine(tanulo);
            //Console.WriteLine(tanulo.kor);
        }
    }
}
