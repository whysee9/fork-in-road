string left = "Town";
string right = "Mountain";

Console.WriteLine("You have arrived at a fork in the road.");
Console.WriteLine($"Choose to go left towards the {left} or right towards the {right}?");

string destination = Console.ReadLine();
if (destination == "left")
{
    Console.WriteLine($"You have arrived at {left}");
}
else if (destination == "right")
{
    Console.WriteLine($"You have arrived at {right}");
}
else
{
    Console.WriteLine("Invalid option");
    Console.ReadLine();
}
