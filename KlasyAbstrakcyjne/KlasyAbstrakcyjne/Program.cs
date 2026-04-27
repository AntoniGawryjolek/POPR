using System;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Security.Cryptography;
using KlasyAbstrakcyjne;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
        //Stwórz klasę abstrakcyjną Bryla dla ostrosłupów.  Stwórz dwie klasy potomne, stożek i czworościan. Stwórz listę brył zawierającą 2 stożki i 3 czworościany.
            
        List<Bryla> bryly = new List<Bryla>();
        bryly.Add(new Stozek(5, 2));
        bryly.Add(new Stozek(3, 4));
        bryly.Add(new Czworoscian(4));
        bryly.Add(new Czworoscian(6));
        bryly.Add(new Czworoscian(8));
        foreach (var bryla in bryly)
        {
            Console.WriteLine($"Pole całkowite: {bryla.PoleCalkowite()}, Objętość: {bryla.Objetosc()}");
        }
                         
        //Stwórz klasę abstrakcyjną Stanowisko, która będzie zawierała abstrakcyjne metody ObliczPremie(), ObliczWynagrodznie() oraz składową dataZatrudnienia i funkcję(nieabstrakcyjną) liczącą dodatek motywacyjny, 1 % za każdy rok pracy.Stwórz klasę dziedziczącą Grafik i zaimplementuj swoje wersje metod, które w klasie bazowej są abstrakcyjne. Premię możesz uwarunkować np. ilością wykonanych projektów.

    }
}