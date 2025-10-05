int gpuPrice = int.Parse(Console.ReadLine());
int connectorPrice = int.Parse(Console.ReadLine());
double elCostPer1Gpu = double.Parse(Console.ReadLine());
double earningsPer1GpuPerDay = double.Parse(Console.ReadLine());

double totalExpenses = (gpuPrice * 13) + (13 * connectorPrice) + 1000;
double earningsPerDay = (earningsPer1GpuPerDay - elCostPer1Gpu) * 13;

double daysNeeded = Math.Ceiling(totalExpenses / earningsPerDay); 



Console.WriteLine(totalExpenses);
Console.WriteLine(daysNeeded);