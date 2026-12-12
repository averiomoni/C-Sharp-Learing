int flip = Random.Shared.Next(0, 2);
string result = flip == 0 ? "heads" : "tails";
Console.WriteLine(result);

int number = Random.Shared.Next(1, 101);
Console.WriteLine(number);

int randomNumber = Random.Shared.Next(1, 11);
Console.WriteLine(randomNumber);

int randomNumber2 = Random.Shared.Next(2, 22);
Console.WriteLine(randomNumber2);
