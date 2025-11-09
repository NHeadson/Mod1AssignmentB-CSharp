using System;
using System.Collections.Generic;

namespace AdvJavaAnimals
{
  internal class Program
  {
    private static readonly FileOutput OutFile = new FileOutput("animals.txt");
    private static readonly FileInput InFile = new FileInput("animals.txt");
    private static void Main(string[] args)
    {
      Console.Clear();
      var zoo = new List<ITalkable>();
      var creator = new AnimalCreator();
      creator.AddAnimal(zoo);

      foreach (var thing in zoo)
      {
        PrintOut(thing);
      }

      foreach (var line in InFile.ReadAllLines())
      {
        Console.WriteLine(line);
      }
    }

    private static void PrintOut(ITalkable p)
    {
      Console.Clear();
      Console.WriteLine($"{p.Name} says = {p.Talk()}\n");
      OutFile.FileWrite($"{p.Name} | {p.Talk()}");
    }
  }
}
