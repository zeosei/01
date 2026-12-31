string Username = "JohnDoe";

Console.WriteLine("Hello, Whats your name?");
Username = Console.ReadLine();
Console.Clear();
Console.WriteLine("Hello, " + Username + "\n" + "Make your Selection:" + "\n" + "Press 1 for expenses" + "\n" + "Press 2 for income" + "\n" + "Press 3 for total report" + "\n" + "Press 4 to exit" + "\n" );
string Choise = Console.ReadLine();

bool HasAnswered = false;

while (!HasAnswered)
{

    if (Choise == "1")
    {
        Console.Clear();
        Console.WriteLine("Feature coming later.");
        HasAnswered = true;
    }
    else if (Choise == "2")
    {
        Console.Clear();
        Console.WriteLine("Feature coming later.");
        HasAnswered = true;
    }
    else if (Choise == "3")
    {
        Console.Clear();
        Console.WriteLine("Feature comming later.");
        HasAnswered = true;
    }
    else if (Choise == "4")
    {
        Environment.Exit(0);
    }
    else
    {
        Console.Clear();
        Console.WriteLine("No correct option chosen please select one of the following options" + "\n" + "Press 1 for expenses" + "\n" + "Press 2 for income" + "\n" + "Press 3 for total report" + "\n" + "Press 4 to exit" + "\n");
        Choise = Console.ReadLine();
    }
}