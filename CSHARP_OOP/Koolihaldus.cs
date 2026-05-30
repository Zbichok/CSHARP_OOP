using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Linq;

namespace CSHARP_OOP
{
    public class Koolihaldus
    {
        private List<Isik> inimesed = new List<Isik>();

        public void LisaInimene(Isik isik)
        {
            inimesed.Add(isik);
        }
        public void LisaInimene(List<Isik> uuedInimesed)
        {
            inimesed.AddRange(uuedInimesed);
        }
        public void KuvaKõik()
        {
            Console.WriteLine("\n--- KOOLI NIMEKIRI ---");

            foreach (var inimene in inimesed)
            {
                inimene.Kirjelda();
            }
        }
        public void OtsiNimeJärgi(string otsitavNimi)
        {
            Console.WriteLine(
                $"\nOtsingu tulemus: {otsitavNimi}");

            foreach (var inimene in inimesed)
            {
                if (inimene.Nimi.ToLower()
                    .Contains(otsitavNimi.ToLower()))
                {
                    inimene.Kirjelda();
                }
            }
        }
        public void Otsi(string nimi)
        {
            OtsiNimeJärgi(nimi);
        }

        public void Otsi(int klass)
        {
            Console.WriteLine(
                $"Otsime klassi järgi: {klass}");

            foreach (var inimene in inimesed)
            {
                if (inimene is Õpilane op &&
                    op.Klass == klass)
                {
                    op.Kirjelda();
                }
            }
        }
        public void SalvestaFaili(string failinimi)
        {
            using (StreamWriter sw = new StreamWriter(failinimi))
            {
                foreach (var inimene in inimesed)
                {
                    sw.WriteLine(inimene.KirjeldaTekstina());
                }
            }

            Console.WriteLine("Andmed salvestatud faili.");
        }

        public void KuvaAinultÕpilased()
        {
            var opilased =
                inimesed.OfType<Õpilane>().ToList();

            foreach (var op in opilased)
            {
                op.Kirjelda();
            }
        }

    }
}
