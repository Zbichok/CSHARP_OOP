using System;
using System.Collections.Generic;
using System.Text;

namespace CSHARP_OOP
{
    public class Õpilane : Isik
    {
        public int Klass { get; set; }
        public Õppevorm Staatus { get; set; }

        public Õpilane(
            string nimi,
            int klass,
            Õppevorm staatus)
            : base(nimi)
        {
            Klass = klass;
            Staatus = staatus;
        }

        public override void Kirjelda()
        {
            Console.WriteLine(
                $"Õpilane: {Nimi}, klass: {Klass}, vorm: {Staatus}");
        }
        public override string KirjeldaTekstina()
        {
            return $"Õpilane: {Nimi}, klass: {Klass}, vorm: {Staatus}";
        }
    }
}
