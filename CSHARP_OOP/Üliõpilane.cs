using System;
using System.Collections.Generic;
using System.Text;

namespace CSHARP_OOP
{
    public class Üliõpilane : Õpilane
    {
        public string Eriala { get; set; }

        public Üliõpilane(
            string nimi,
            int kursus,
            Õppevorm staatus,
            string eriala)
            : base(nimi, kursus, staatus)
        {
            Eriala = eriala;
        }

        public override void Kirjelda()
        {
            Console.WriteLine(
                $"Üliõpilane: {Nimi}, kursus: {Klass}, vorm: {Staatus}, eriala: {Eriala}");
        }
        public override string KirjeldaTekstina()
        {
            return $"Üliõpilane: {Nimi}, eriala: {Eriala}";
        }
    }
}