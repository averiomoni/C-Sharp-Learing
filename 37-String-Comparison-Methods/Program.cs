string value1 = " a";
string value2 = "A ";

Console.WriteLine(value1.Trim().ToLower() == value2.Trim().ToLower());

string value3 = " a";
string value4 = "A ";
string value5 = " a";
string value6 = "A ";
string value7 = " a";
string value8 = "A ";


Console.WriteLine(value3.Trim().ToLower() == value4.Trim().ToLower());
Console.WriteLine(value5.Trim().ToLower() == value6.Trim().ToLower());
Console.WriteLine(value7.Trim().ToLower() == value8.Trim().ToLower());
