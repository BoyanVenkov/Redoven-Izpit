int foodBought = int.Parse(Console.ReadLine()) * 1000;
string foodEaten = Console.ReadLine();
int days = 0;

if (foodEaten == "Adopted")
{
    Console.WriteLine($"Food is enough! Leftovers: {foodBought} grams.");
    return;
}


while (foodEaten != "Adopted")
{
    int foodEatenParsed = int.Parse(foodEaten);
    foodBought -= foodEatenParsed;
    foodEaten = Console.ReadLine();
}
if (foodBought >= 0)
{
    Console.WriteLine($"Food is enough! Leftovers: {Math.Abs(foodBought)} grams.");
}
if (foodBought < 0)
{
    Console.WriteLine($"Food is not enough. You need {Math.Abs(foodBought)} grams more.");
}
