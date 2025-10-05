int cats = int.Parse(Console.ReadLine());


int group1 = 0;
int group2 = 0;
int group3 = 0;
double totalFood = 0;

for (int i = 1; i <= cats; i++)
{
    double ammountOfFood = double.Parse(Console.ReadLine());

    if (ammountOfFood >= 100 & ammountOfFood < 200)
    {
        group1++;
        totalFood += ammountOfFood;
    }
    if (ammountOfFood >= 200 & ammountOfFood < 300)
    {
        group2++;
        totalFood += ammountOfFood;
    }
    if (ammountOfFood >= 300 & ammountOfFood < 400)
    {
        group3++;
        totalFood += ammountOfFood;
    }
}
double priceForFood = totalFood / 1000 * 12.45;

Console.WriteLine($"Group 1: {group1} cats.");
Console.WriteLine($"Group 2: {group2} cats.");
Console.WriteLine($"Group 3: {group3} cats.");
Console.WriteLine($"Price for food per day: {priceForFood:f2} lv.");

