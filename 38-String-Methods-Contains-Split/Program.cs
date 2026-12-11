string pangram = "The quick brown fox jumps over the lazy dog.";

Console.WriteLine(pangram.Contains("fox"));
Console.WriteLine(pangram.Contains("cow"));

string[] words = pangram.Split(' ');

Console.WriteLine(words[3]);
Console.WriteLine(words[5]);


string[] words2 = pangram.Split(' ', StringSplitOptions.RemoveEmptyEntries);
Console.WriteLine(words2[3]);
Console.WriteLine(words2[5]);

string[] words3 = pangram.Split(new char[] { ' ', '.' }, StringSplitOptions.RemoveEmptyEntries);
Console.WriteLine(words3[3]);
Console.WriteLine(words3[5]);

string[] words4 = pangram.Split(new string[] { " ", "." }, StringSplitOptions.RemoveEmptyEntries);
Console.WriteLine(words4[3]);
Console.WriteLine(words4[5]);
