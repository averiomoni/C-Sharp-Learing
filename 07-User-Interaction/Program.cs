Console.Write("Enter your name: ");
string name = Console.ReadLine() ?? "";

Console.Write("Enter your age: ");
string ageInput = Console.ReadLine() ?? "";

int age = int.Parse(ageInput);

Console.WriteLine();
Console.WriteLine($"Hello, {name}!");
Console.WriteLine($"You are {age} years old.");
Console.WriteLine($"Nice to meet you, {name}!");
