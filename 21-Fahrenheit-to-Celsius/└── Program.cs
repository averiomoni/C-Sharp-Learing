
using System;

Console.WriteLine("==========================================");
Console.WriteLine("          TEMPERATURE CONVERTER");
Console.WriteLine("==========================================");

Console.WriteLine();
Console.WriteLine(" 1. Fahrenheit to Celsius");
Console.WriteLine(" 2. Celsius to Fahrenheit");
Console.WriteLine(" 3. Check Positive Temperature");
Console.WriteLine(" 4. Check Negative Temperature");
Console.WriteLine(" 5. Check Freezing Point");
Console.WriteLine(" 6. Check Boiling Point");
Console.WriteLine(" 7. Check Above 30°C");
Console.WriteLine(" 8. Check Below 20°C");
Console.WriteLine(" 9. Check Temperature Range");
Console.WriteLine("10. Check Comfortable Temperature");
Console.WriteLine("11. Check Extreme Temperature");
Console.WriteLine("12. Check Freezing OR Boiling");
Console.WriteLine("13. Check NOT Freezing");
Console.WriteLine("14. Check Even Temperature");
Console.WriteLine("15. Check Odd Temperature");
Console.WriteLine("16. Check Temperature Multiple of 5");
Console.WriteLine("17. Check Temperature Multiple of 10");
Console.WriteLine("18. Celsius to Fahrenheit (Extra)");
Console.WriteLine("19. Fahrenheit to Celsius (Extra)");
Console.WriteLine("20. Full Temperature Analysis");

Console.WriteLine();
Console.Write("Choose an option (1-20): ");

if (!int.TryParse(Console.ReadLine(), out int choice))
{
    Console.WriteLine("Invalid input! Please enter a number.");
}
else if (choice < 1 || choice > 20)
{
    Console.WriteLine("Invalid option! Choose between 1 and 20.");
}
else
{
    if (choice == 1 || choice == 19)
    {
        Console.Write("Enter Fahrenheit: ");

        if (decimal.TryParse(Console.ReadLine(), out decimal fahrenheit))
        {
            decimal celsius = (fahrenheit - 32) * 5 / 9;

            Console.WriteLine();
            Console.WriteLine("===== CONVERSION RESULT =====");
            Console.WriteLine($"{fahrenheit:F1}°F = {celsius:F1}°C");
        }
        else
        {
            Console.WriteLine("Invalid temperature! Please enter a number.");
        }
    }
    else if (choice == 2 || choice == 18)
    {
        Console.Write("Enter Celsius: ");

        if (decimal.TryParse(Console.ReadLine(), out decimal celsius))
        {
            decimal fahrenheit = (celsius * 9 / 5) + 32;

            Console.WriteLine();
            Console.WriteLine("===== CONVERSION RESULT =====");
            Console.WriteLine($"{celsius:F1}°C = {fahrenheit:F1}°F");
        }
        else
        {
            Console.WriteLine("Invalid temperature! Please enter a number.");
        }
    }
    else
    {
        Console.Write("Enter temperature in Celsius: ");

        if (decimal.TryParse(Console.ReadLine(), out decimal temperature))
        {
            Console.WriteLine();

            if (choice == 3)
            {
                if (temperature > 0)
                    Console.WriteLine("Positive temperature.");
                else if (temperature < 0)
                    Console.WriteLine("Negative temperature.");
                else
                    Console.WriteLine("Temperature is zero.");
            }
            else if (choice == 4)
            {
                if (temperature < 0)
                    Console.WriteLine("Negative temperature.");
                else
                    Console.WriteLine("Temperature is not negative.");
            }
            else if (choice == 5)
            {
                if (temperature <= 0)
                    Console.WriteLine("At or below freezing point.");
                else
                    Console.WriteLine("Above freezing point.");
            }
            else if (choice == 6)
            {
                if (temperature >= 100)
                    Console.WriteLine("At or above boiling point.");
                else
                    Console.WriteLine("Below boiling point.");
            }
            else if (choice == 7)
            {
                if (temperature > 30)
                    Console.WriteLine("Temperature is above 30°C.");
                else
                    Console.WriteLine("Temperature is 30°C or lower.");
            }
            else if (choice == 8)
            {
                if (temperature < 20)
                    Console.WriteLine("Temperature is below 20°C.");
                else
                    Console.WriteLine("Temperature is 20°C or higher.");
            }
            else if (choice == 9)
            {
                if (temperature >= 20 && temperature <= 30)
                    Console.WriteLine("Temperature is between 20°C and 30°C.");
                else
                    Console.WriteLine("Temperature is outside the range.");
            }
            else if (choice == 10)
            {
                if (temperature >= 18 && temperature <= 27)
                    Console.WriteLine("Comfortable temperature.");
                else
                    Console.WriteLine("Not in the comfortable range.");
            }
            else if (choice == 11)
            {
                if (temperature < 0 || temperature > 40)
                    Console.WriteLine("Extreme temperature!");
                else
                    Console.WriteLine("Temperature is not extreme.");
            }
            else if (choice == 12)
            {
                if (temperature == 0 || temperature == 100)
                    Console.WriteLine("Freezing or boiling point detected.");
                else
                    Console.WriteLine("Neither freezing nor boiling point.");
            }
            else if (choice == 13)
            {
                if (!(temperature == 0))
                    Console.WriteLine("Temperature is NOT exactly 0°C.");
                else
                    Console.WriteLine("Temperature is exactly 0°C.");
            }
            else if (choice == 14)
            {
                if (temperature % 1 == 0 && temperature % 2 == 0)
                    Console.WriteLine("Even whole number.");
                else
                    Console.WriteLine("Not an even whole number.");
            }
            else if (choice == 15)
            {
                if (temperature % 1 == 0 && temperature % 2 != 0)
                    Console.WriteLine("Odd whole number.");
                else
                    Console.WriteLine("Not an odd whole number.");
            }
            else if (choice == 16)
            {
                if (temperature % 5 == 0)
                    Console.WriteLine("Temperature is divisible by 5.");
                else
                    Console.WriteLine("Temperature is not divisible by 5.");
            }
            else if (choice == 17)
            {
                if (temperature % 10 == 0)
                    Console.WriteLine("Temperature is divisible by 10.");
                else
                    Console.WriteLine("Temperature is not divisible by 10.");
            }
            else if (choice == 20)
            {
                Console.WriteLine("===== FULL TEMPERATURE ANALYSIS =====");

                if (temperature < 0)
                    Console.WriteLine("Status: Below freezing point.");
                else if (temperature == 0)
                    Console.WriteLine("Status: Freezing point.");
                else if (temperature < 18)
                    Console.WriteLine("Status: Cold.");
                else if (temperature <= 27)
                    Console.WriteLine("Status: Comfortable.");
                else if (temperature < 40)
                    Console.WriteLine("Status: Hot.");
                else
                    Console.WriteLine("Status: Extreme heat.");

                decimal fahrenheit = (temperature * 9 / 5) + 32;

                Console.WriteLine();
                Console.WriteLine($"Celsius: {temperature:F1}°C");
                Console.WriteLine($"Fahrenheit: {fahrenheit:F1}°F");

                Console.WriteLine();

                if (temperature >= 20 && temperature <= 30)
                    Console.WriteLine("Range: Normal range.");
                else
                    Console.WriteLine("Range: Outside normal range.");

                if (temperature == 0 || temperature == 100)
                    Console.WriteLine("Special point: Freezing or boiling point.");
                else
                    Console.WriteLine("Special point: Neither freezing nor boiling.");
            }
        }
        else
        {
            Console.WriteLine("Invalid temperature! Please enter a valid number.");
        }
    }
}

Console.WriteLine();
Console.WriteLine("==========================================");
Console.WriteLine("       Thank you for using the program!");
Console.WriteLine("==========================================");

Console.WriteLine();
Console.Write("Press any key to exit...");
Console.ReadKey();
