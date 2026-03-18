
using System;

public class HelloWorld
{
    public static void Main(string[] args)
    {
        string s = Console.ReadLine();
        int c = 0;

        foreach (char x in s)
        {
            if (x == '(') c++;
            if (x == ')') c--;
            if (c < 0) break;
        }

        Console.WriteLine(c == 0 ? "Duzdur" : "Sehvdir");
    }
}
