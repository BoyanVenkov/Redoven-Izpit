int location = int.Parse(Console.ReadLine());

for (int i = 0; i < location; i++)
{
    double expectations = double.Parse(Console.ReadLine());
    int daysSpend = int.Parse(Console.ReadLine());

    double totalGold = 0;

    for (int j = 0; j < daysSpend; j++)
    {
        double goldMined = double.Parse(Console.ReadLine());
        totalGold += goldMined;
    }

    double averageGoldPerDay = totalGold / daysSpend;

    if (averageGoldPerDay >= expectations)
    {
        Console.WriteLine($"Good job! Average gold per day: {averageGoldPerDay:f2}.");
    }
    else
    {
        Console.WriteLine($"You need {expectations - averageGoldPerDay:f2} gold.");
    }
}
    