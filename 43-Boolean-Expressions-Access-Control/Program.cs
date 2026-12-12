string permission = "Admin|Manager";
int level = 55;

if (permission.Contains("Admin") && level > 55)
{
    Console.WriteLine("Welcome, Super Admin user.");
}
else if (permission.Contains("Admin") && level <= 55)
{
    Console.WriteLine("Welcome, Admin user.");
}
else if (permission.Contains("Manager") && level >= 20)
{
    Console.WriteLine("Contact an Admin for access.");
}
else
{
    Console.WriteLine("You do not have sufficient privileges.");
}

string userRole = "Admin";
int userLevel = 60;

if (userRole == "Admin" && userLevel > 55)
{
    Console.WriteLine("Welcome, Super Admin user.");
}
else if (userRole == "Admin" && userLevel <= 55)
{
    Console.WriteLine("Welcome, Admin user.");
}
else if (userRole == "Manager" && userLevel >= 20)
{
    Console.WriteLine("Contact an Admin for access.");
}
else
{
    Console.WriteLine("You do not have sufficient privileges.");
}
