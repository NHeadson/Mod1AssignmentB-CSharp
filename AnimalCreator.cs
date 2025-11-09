using System;
using System.Collections.Generic;

namespace AdvJavaAnimals
{
	public class AnimalCreator
	{
		public void AddAnimal(List<ITalkable> zoo)
		{
			while (true)
			{
				Console.Write("Which animal to create (Dog, Cat, Teacher): ");
				var type = Console.ReadLine()?.Trim();
				if (string.IsNullOrEmpty(type))
				{
					Console.WriteLine("Please enter a type.");
					continue;
				}

				try
				{
					switch (type.ToLower())
					{
						case "dog":
							Console.Write("Enter dog name: ");
							var dName = Console.ReadLine()?.Trim() ?? "";
							Console.Write($"Is {dName} a good dog? (yes/no): ");
							var boolStr = Console.ReadLine()?.Trim().ToLower() ?? "";
							bool isGood;
							if (boolStr == "yes" || boolStr == "y")
								isGood = true;
							else if (boolStr == "no" || boolStr == "n")
								isGood = false;
							else
								throw new ArgumentException("Expected yes or no.");
							zoo.Add(new Dog(isGood, dName));
							return;

						case "cat":
							Console.Write("Enter a number for how many mice have been caught: ");
							var intStr = Console.ReadLine()?.Trim() ?? "";
							if (!int.TryParse(intStr, out var mice))
								throw new ArgumentException("Expected an integer.");
							Console.Write("Enter cat name: ");
							var cName = Console.ReadLine()?.Trim() ?? "";
							zoo.Add(new Cat(mice, cName));
							return;

						case "teacher":
							Console.Write("Enter teacher's age (int): ");
							var ageStr = Console.ReadLine()?.Trim() ?? "";
							if (!int.TryParse(ageStr, out var age))
								throw new ArgumentException("Expected an integer.");
							Console.Write("Enter teacher name: ");
							var tName = Console.ReadLine()?.Trim() ?? "";
							zoo.Add(new Teacher(age, tName));
							return;

						default:
							Console.WriteLine("Invalid type. Enter Dog, Cat, or Teacher.");
							break;
					}
				}
				catch (ArgumentException ex)
				{
					Console.WriteLine($"Input error: {ex.Message}");
				}
			}
		}
	}
}
