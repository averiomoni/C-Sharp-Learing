Console.Write("What is your name? ");
string name = Console.ReadLine() ?? "";

Console.Write("How old are you? ");
string age = Console.ReadLine() ?? "";

Console.Write("Where are you from? ");
string country = Console.ReadLine() ?? "";

Console.WriteLine();
Console.WriteLine($"Hello, {name}!");
Console.WriteLine($"You are {age} years old.");
Console.WriteLine($"You are from {country}.");
Console.WriteLine("Nice to meet you! Have a wonderful day!");
