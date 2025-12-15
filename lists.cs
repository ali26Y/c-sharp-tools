using System;
using System.Collections.Generic;

public class Lists
{
    public List<string> Names = new List<string>();

    public static void Main()
    {
        List<string> names = ["Bob", "Charlie", "Alice"];
        names.Sort();
        foreach (var name in names)
        {
            Console.WriteLine($"Hello {name.ToUpper()}!");
        }

        var index = names.IndexOf("Not Found");
        if (index == -1)
        {
            Console.WriteLine($"When an item is not found, IndexOf returns {index}");
        }
        else
        {
            Console.WriteLine($"The name {names[index]} is at index {index}");
        }
    }
}





