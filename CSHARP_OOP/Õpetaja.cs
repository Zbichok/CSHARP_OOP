using System;
using System.Collections.Generic;
using System.Text;

namespace CSHARP_OOP
{
    public class Õpetaja : Isik, ITööline, IHindaja
    {
        public string Aine { get; set; }
        public double Tunnitasu { get; set; }
        public int TunnidNädalas { get; set; }

        public Õpetaja(
            string nimi,
            string aine,
            double tunnitasu)
            : base(nimi)
        {
            Aine = aine;
            Tunnitasu = tunnitasu;
            TunnidNädalas = 20;
        }

        public Õpetaja(
            string nimi,
            string aine,
            double tunnitasu,
            int tunnidNädalas)
            : base(nimi)
        {
            Aine = aine;
            Tunnitasu = tunnitasu;
            TunnidNädalas = tunnidNädalas;
        }

        public override void Kirjelda()
        {
            Console.WriteLine(
                $"Õpetaja: {Nimi}, aine: {Aine}");
        }

        public virtual double ArvutaPalk()
        {
            return Tunnitasu * TunnidNädalas * 4;
        }

        public void Hinda(string hinne)
        {
            Console.WriteLine(
                $"{Nimi} pani hindeks {hinne}");
        }
        public override string KirjeldaTekstina()
        {
            return $"Õpetaja: {Nimi}, aine: {Aine}";
        }

    }

}