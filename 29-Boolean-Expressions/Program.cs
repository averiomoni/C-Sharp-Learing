int age = 20;
bool hasLicense = true;
if (age >= 18 && hasLicense)
{
    Console.WriteLine("You are eligible to drive.");
}
else
{
    Console.WriteLine("You are not eligible to drive.");
}


int number = 10;
Console.WriteLine("The number is: " + number);
bool isEven = (number % 2 == 0);
Console.WriteLine("Is the number even? " + isEven);

if (isEven)
{
    Console.WriteLine("The number is even.");
}
else
{
    Console.WriteLine("The number is odd.");
}


int score = 85;
Console.WriteLine("The score is: " + score);
bool isPassing = (score >= 60);
Console.WriteLine("Is the student passing? " + isPassing);
if (isPassing)
{
    Console.WriteLine("The student is passing.");
}
else
{
    Console.WriteLine("The student is failing.");
}


int temperature = 75;
Console.WriteLine("The temperature is: " + temperature);
bool isHot = (temperature > 70);
Console.WriteLine("Is it hot? " + isHot);
if (isHot)
{
    Console.WriteLine("It is hot outside.");
}
else
{
    Console.WriteLine("It is not hot outside.");
}



int number1 = 15;
Console.WriteLine("The first number is: " + number1);
int number2 = 20;
Console.WriteLine("The second number is: " + number2);
bool isGreater = (number1 > number2);
Console.WriteLine("Is the first number greater than the second? " + isGreater);
