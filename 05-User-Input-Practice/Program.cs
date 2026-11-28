Console.Write("Whats your name? ");
string name = Console.ReadLine();
string greeting = $"Hello, {name}!";
Console.WriteLine(greeting);

Console.Write("How old are you? ");
string ageInput = Console.ReadLine();
int age = int.Parse(ageInput);
Console.WriteLine($"You are {age} years old.");

Console.Write("What is your favorite color? ");
string color = Console.ReadLine();
int colorLength = color.Length;
Console.WriteLine($"Your favorite color is {color}, which has {colorLength} characters.");

Console.Write("What is your favorite number? ");
string numberInput = Console.ReadLine();
int favoriteNumber = int.Parse(numberInput);
Console.WriteLine($"Your favorite number is {favoriteNumber}.");

Console.Write("What is your favorite animal? ");
string animal = Console.ReadLine();
Console.WriteLine($"Your favorite animal is {animal}.");
Console.WriteLine($"Your favorite animal is {animal}, which has {animal.Length} characters.");

Console.Write("What is your favorite food? ");
string food = Console.ReadLine();
int foodLength = food.Length;
Console.WriteLine($"Your favorite food is {food}, which has {foodLength} characters.");

Console.Write("What is your favorite hobby? ");
string hobby = Console.ReadLine();
int hobbyLength = hobby.Length;
Console.WriteLine($"Your favorite hobby is {hobby}, which has {hobbyLength} characters.");

Console.Write("What is your favorite movie? ");
string movie = Console.ReadLine();
int movieLength = movie.Length;
Console.WriteLine($"Your favorite movie is {movie}, which has {movieLength} characters.");
