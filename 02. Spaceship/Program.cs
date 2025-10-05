double sideA = double.Parse(Console.ReadLine());
double sideB = double.Parse(Console.ReadLine());
double height = double.Parse(Console.ReadLine());
double avgAstronaughtHeight = double.Parse(Console.ReadLine());

double astronaughtRoomSize = 2 * 2 * (avgAstronaughtHeight + 0.40);
double roomSize = sideA * sideB * height;

double rooms = Math.Floor(roomSize / astronaughtRoomSize);

if (rooms < 3)
{
    Console.WriteLine($"The spacecraft is too small.");

}
if (rooms >=3 & rooms <=10)
{
    Console.WriteLine($"The spacecraft holds {rooms} astronauts.");
}
if (rooms > 10)
{
    Console.WriteLine("The spacecraft is too big.");
}

