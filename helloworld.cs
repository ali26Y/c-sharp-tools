// Console.WriteLine("Hello, World!");

string aFriend = "Alice";
// Console.WriteLine("Hello, " + aFriend + "!");

// Console.WriteLine($"hello my friend: {aFriend}");

string secondFriend = "second friend";

// Console.WriteLine($"hello second friend {secondFriend}");

// Console.WriteLine($"The name {aFriend} has {aFriend.Length} letters");


string greeting = "      Hello World!       ";
// Console.WriteLine($"[{greeting}]");

string trimmedGreeting = greeting.TrimStart();
// Console.WriteLine($"[{trimmedGreeting}]");

trimmedGreeting = greeting.TrimEnd();
// Console.WriteLine($"[{trimmedGreeting}]");

trimmedGreeting = greeting.Trim();
// Console.WriteLine($"[{trimmedGreeting}]");


string sayHello = "Hello World!";
// Console.WriteLine(sayHello);

sayHello = sayHello.Replace("Hello World", "Greetings");

// Console.WriteLine($"new greeting: {sayHello}");

// Console.WriteLine($"{sayHello.ToLower()}");
// Console.WriteLine($"{sayHello.ToUpper()}");

string songLyrics = "You say goodbye, and I say hello";
// Console.WriteLine(songLyrics.Contains("goodbye"));
// Console.WriteLine(songLyrics.Contains("greetings"));


// decimal c = 1.0M;
// decimal d = 3.0M;
// Console.WriteLine(c / d);

Console.WriteLine("");
Console.WriteLine("value --->");


var pt = (X: 1, Y: 2);

var slope = (double)pt.Y / (double)pt.X;
Console.WriteLine($"A line from the origin to the point {pt} has a slope of {slope}.");
pt.X = pt.X + 5;
Console.WriteLine($"The point is now at {pt}.");

var subscript = (A: 0, B: 0);
subscript = pt;
Console.WriteLine(subscript);

int a = 5;
int b = 3;
int c = 4;
if ((a + b + c > 10) && (a == b))
{
    Console.WriteLine("The answer is greater than 10");
    Console.WriteLine("And the first number is equal to the second");
}
else
{
    Console.WriteLine("The answer is not greater than 10");
    Console.WriteLine("Or the first number is not equal to the second");
}

if ((a + b + c < 10) || (a == b))
    Console.WriteLine("");
    Console.WriteLine("");
    Console.WriteLine("The answer is greater than 10");
    Console.WriteLine("Or the first number is equal to the second");


Console.WriteLine("");
Console.WriteLine("");
int counter = 0;
do
{
    Console.WriteLine($"Hello World! The counter is {counter}");
    counter++;
} while (counter < 10);


Console.WriteLine("");
Console.WriteLine("");
for (int counterNew = 0; counterNew < 10; counterNew++)
{
    Console.WriteLine($"Hello World! The counter is {counterNew}");
}

Console.WriteLine("");
Console.WriteLine("");
for (int row = 1; row < 11; row++)
{
    for (char column = 'a'; column < 'k'; column++)
    {
        Console.WriteLine($"The cell is ({row}, {column})");
    }
}