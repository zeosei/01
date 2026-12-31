string Username = "";
//start of the console app.
//first line asks the name of the user the second line waits for and answer.
Console.WriteLine("Hello, Whats your name?");
Username = Console.ReadLine();
// console.clear whipes previous text out of the terminal
Console.Clear();
//here is the user is being greeted by name, after the first question and presented with option for a menu, after the presentation the terminal waits for input.
Console.WriteLine("Hello, " + Username + "\n" + "Make your Selection:" + "\n" + "Press 1 for expenses" + "\n" + "Press 2 for income" + "\n" + "Press 3 for total report" + "\n" + "Press 4 to exit" + "\n" );
string Choise = Console.ReadLine();
//this bool checks if the user has answered
bool HasAnswered = false;
//this while loop keeps running until the user gave a correct answer responding to 1 of the menu items in the if loop is the hasanswered set to true to break the while loop, in the else statement is if no correct answer is given it will return to the start.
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