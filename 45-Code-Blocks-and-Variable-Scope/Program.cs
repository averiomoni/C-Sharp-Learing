int value;

if (true)
{
    value = 10;
    Console.WriteLine($"Inside the code block: {value}");
}

Console.WriteLine($"Outside the code block: {value}");

int anotherValue = 20;
Console.WriteLine($"Another value: {anotherValue}");


int sum = value + anotherValue;
Console.WriteLine($"Sum: {sum}");

int difference = anotherValue - value;
Console.WriteLine($"Difference: {difference}");

int product = value * anotherValue;
Console.WriteLine($"Product: {product}");

int quotient = anotherValue / value;
Console.WriteLine($"Quotient: {quotient}");

int remainder = anotherValue % value;
Console.WriteLine($"Remainder: {remainder}");


int incrementedValue = value + 1;
Console.WriteLine($"Incremented value: {incrementedValue}");


int decrementedValue = anotherValue - 1;
Console.WriteLine($"Decremented value: {decrementedValue}");

int doubledValue = value * 2;
Console.WriteLine($"Doubled value: {doubledValue}");
