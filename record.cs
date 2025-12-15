// using System;

public record Point(int X, int Y)
{
    public double Slope() => (double)Y / (double)X;
}

public class Record
{
    public static void Main()
    {
        Point pt = new Point(1, 1);
        var pt2 = pt with { Y = 10 };
        Console.WriteLine($"The two points are {pt} and {pt2}");
        Console.WriteLine($"Slope of pt: {pt2.Slope()}");
    }
}
