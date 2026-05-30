using System;
using System.Collections.Generic;
using System.Text;

namespace CSHARP_OOP
{
    public class Kursus
    {
        public string Nimi { get; set; }

        public Õpetaja VastutavÕpetaja
        {
            get;
            set;
        }

        public Kursus(
            string nimi,
            Õpetaja õpetaja)
        {
            Nimi = nimi;
            VastutavÕpetaja = õpetaja;
        }

        public void KuvaInfo()
        {
            Console.WriteLine(
                $"Kursus: {Nimi}");

            Console.WriteLine(
                $"Õpetaja: {VastutavÕpetaja.Nimi}");
        }
    }
}