using System;
using System.Collections.Generic;
using System.Text;

namespace CSHARP_OOP
{
    public class Direktor : Õpetaja
    {
        public double Lisatasu { get; set; }

        public Direktor(
            string nimi,
            string aine,
            double tunnitasu,
            int tunnidNädalas,
            double lisatasu)
            :base(nimi, aine, tunnitasu, tunnidNädalas)
        {
            Lisatasu = lisatasu;
        }

        public override double ArvutaPalk()
        {
            return base.ArvutaPalk() + Lisatasu;
        }

        public override void Kirjelda()
        {
            Console.WriteLine(
                $"Direktor: {Nimi}, lisatasu: {Lisatasu}€");
        }
        public override string KirjeldaTekstina()
        {
            return $"Direktor: {Nimi}";
        }
    }
}
