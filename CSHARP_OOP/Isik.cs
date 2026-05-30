using System;
using System.Collections.Generic;
using System.Text;

namespace CSHARP_OOP
{
    public abstract class Isik
    {
        public string Nimi { get; set; }

        public static int InimesteKoguarv = 0;

        public Isik(string nimi)
        {
            Nimi = nimi;
            InimesteKoguarv++;
        }

        public abstract void Kirjelda();

        public abstract string KirjeldaTekstina();

        private int sünniaasta;
        public int Sünniaasta
        {
            get
            {
                return sünniaasta;
            }
            set
            {
                if (value < 1900 ||
                    value > DateTime.Now.Year)
                {
                    throw new ArgumentException(
                        "Vigane aasta!");
                }

                sünniaasta = value;
            }
        }
    }
}
