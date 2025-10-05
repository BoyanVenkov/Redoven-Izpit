string month = Console.ReadLine();
int hoursSpend = int.Parse(Console.ReadLine());
int people = int.Parse(Console.ReadLine());
string dayTime = Console.ReadLine();

double price = 0;

if (month == "march" | month == "april" | month == "may")
{
    if (dayTime == "day")
    {
        price = 10.50;
    }
    if (dayTime == "night")
    {
        price = 8.40;
    }
    if (people >= 4)
    {
        price *= 0.9;
    }
    if (hoursSpend >= 5)
    {
        price *= 0.50;
    }
    Console.WriteLine($"Price per person for one hour: {price:f2}");
    Console.WriteLine($"Total cost of the visit: {price * people * hoursSpend:f2}");
}
if (month == "june" | month == "july" | month == "august")
{
    if (dayTime == "day")
    {
        price = 12.60;
    }
    if (dayTime == "night")
    {
        price = 10.20;
    }
    if (people >= 4)
    {
        price *= 0.9;
    }
    if (hoursSpend >= 5)
    {
        price *= 0.50;
    }
    Console.WriteLine($"Price per person for one hour: {price:f2}");
    Console.WriteLine($"Total cost of the visit: {price * people * hoursSpend:f2}");
}