using CSHARP_OOP;
using System;
using System.Collections.Generic;
using System.Text;

class Program
{
    static void Main()
    {
        Koolihaldus kool = new Koolihaldus();
        Õpetaja op =
            new Õpetaja(
                "Mati",
                "Programmeerimine",
                25,
                20);
        Õpilane opilane =
            new Õpilane(
                "Mari",
                10,
                Õppevorm.Päevane);
        Üliõpilane uliopilane =
            new Üliõpilane(
                "Karl",
                2,
                Õppevorm.Kaugõpe,
                "Informaatika");
        Direktor direktor =
            new Direktor(
                "Jaan",
                "Juhtimine",
                30,
                20,
                1500);
        kool.LisaInimene(op);
        kool.LisaInimene(opilane);
        kool.LisaInimene(uliopilane);
        kool.LisaInimene(direktor);
        kool.KuvaKõik();
        Console.WriteLine();
        op.Hinda("5");
        Console.WriteLine(
            $"Õpetaja palk: {op.ArvutaPalk()} €");
        Console.WriteLine(
            $"Direktori palk: {direktor.ArvutaPalk()} €");
        kool.OtsiNimeJärgi("Mari");
        Console.WriteLine(
            $"\nKokku loodud isikuid: {Isik.InimesteKoguarv}");

        kool.SalvestaFaili("kool.txt");

        try
        {
            opilane.Sünniaasta = 3000;
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(
                $"Viga: {ex.Message}");
        }
        kool.KuvaAinultÕpilased();

        Kursus kursus =
    new Kursus(
        "C# Algkursus",
        op);

        kursus.KuvaInfo();
    }

}