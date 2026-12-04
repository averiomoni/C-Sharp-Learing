int total = 20;
if (total > 10)
{
    Console.WriteLine("Total is greater than 10.");
}
else
{
    Console.WriteLine("Total is 10 or less.");
}

int number = 5;
if (number > 10)
{
    Console.WriteLine("Number is greater than 10.");
}
else
{
    Console.WriteLine("Number is 10 or less.");
}

int age = 25;
if (age >= 18)
{
    Console.WriteLine("Age is 18 or greater.");
}
else
{
    Console.WriteLine("Age is less than 18.");
}

int score = 85;
if (score >= 90)
{
    Console.WriteLine("Score is an A.");
}
else if (score >= 80)
{
    Console.WriteLine("Score is a B.");
}
else if (score >= 70)
{
    Console.WriteLine("Score is a C.");
}
else if (score >= 60)
{
    Console.WriteLine("Score is a D.");
}
else
{
    Console.WriteLine("Score is an F.");
}

int temperature = 75;
if (temperature > 80)
{
    Console.WriteLine("It's hot outside.");
}
else if (temperature >= 60)
{
    Console.WriteLine("It's warm outside.");
}
else
{
    Console.WriteLine("It's cold outside.");
}

int dayOfWeek = 3;
switch (dayOfWeek)
{
    case 1:
        Console.WriteLine("It's Monday.");
        break;
    case 2:
        Console.WriteLine("It's Tuesday.");
        break;
    case 3:
        Console.WriteLine("It's Wednesday.");
        break;
    case 4:
        Console.WriteLine("It's Thursday.");
        break;
    case 5:
        Console.WriteLine("It's Friday.");
        break;
    case 6:
        Console.WriteLine("It's Saturday.");
        break;
    case 7:
        Console.WriteLine("It's Sunday.");
        break;
    default:
        Console.WriteLine("Invalid day of the week.");
        break;
}

int month = 4;
if (month == 1)
{
    Console.WriteLine("It's January.");
}
else if (month == 2)
{
    Console.WriteLine("It's February.");
}
else if (month == 3)
{
    Console.WriteLine("It's March.");
}
else if (month == 4)
{
    Console.WriteLine("It's April.");
}
else if (month == 5)
{
    Console.WriteLine("It's May.");
}
else if (month == 6)
{
    Console.WriteLine("It's June.");
}
else if (month == 7)
{
    Console.WriteLine("It's July.");
}
else if (month == 8)
{
    Console.WriteLine("It's August.");
}
else if (month == 9)
{
    Console.WriteLine("It's September.");
}
else if (month == 10)
{
    Console.WriteLine("It's October.");
}
else if (month == 11)
{
    Console.WriteLine("It's November.");
}
else if (month == 12)
{
    Console.WriteLine("It's December.");
}
else
{
    Console.WriteLine("Invalid month.");
}

int day = 15;
if (day >= 1 && day <= 31)
{
    Console.WriteLine("It's a valid day of the month.");
}
else
{
    Console.WriteLine("It's an invalid day of the month.");
}

int year = 2024;
if (year % 4 == 0)
{
    if (year % 100 == 0)
    {
        if (year % 400 == 0)
        {
            Console.WriteLine("It's a leap year.");
        }
        else
        {
            Console.WriteLine("It's not a leap year.");
        }
    }
    else
    {
        Console.WriteLine("It's a leap year.");
    }
}
else
{
    Console.WriteLine("It's not a leap year.");
}

int numberToCheck = 7;
if (numberToCheck % 2 == 0)
{
    Console.WriteLine("The number is even.");
}
else
{
    Console.WriteLine("The number is odd.");
}

int grade = 85;
if (grade >= 90)
{
    Console.WriteLine("Grade is an A.");
}
else if (grade >= 80)
{
    Console.WriteLine("Grade is a B.");
}
else if (grade >= 70)
{
    Console.WriteLine("Grade is a C.");
}
else if (grade >= 60)
{
    Console.WriteLine("Grade is a D.");
}
else
{
    Console.WriteLine("Grade is an F.");
}

int numberToCheck2 = 15;
if (numberToCheck2 > 0)
{
    Console.WriteLine("The number is positive.");
}
else if (numberToCheck2 < 0)
{
    Console.WriteLine("The number is negative.");
}
else
{
    Console.WriteLine("The number is zero.");
}
