Random numbers = new Random();//10 Random Numbers
List<int> eNumbers = new List<int>();

for (int i = 0; i < 10; i++)
{
    int eNumbers2 = numbers.Next(1, 101);
    eNumbers.Add(eNumbers2);
}

Console.WriteLine("Your Elements: ");//List of numbers
foreach (int num in eNumbers)
{
    Console.WriteLine(num);
}

Console.WriteLine();

eNumbers.Sort();//Numerical Order
Console.WriteLine("Numbers in numerical order:");
foreach (int num in eNumbers)
{
    Console.WriteLine(num);
}

Dictionary<int, int> frequency = new Dictionary<int, int>();

foreach (int num in eNumbers)
{
    if (frequency.ContainsKey(num))
    {
        frequency[num]++;
    }
    else
    {
        frequency[num] = 1;
    }
}

int maxFrequency = frequency.Values.Max();

List<int> mode = new List<int>();
foreach (var pair in frequency)
{
    if (pair.Value == maxFrequency)
    {
        mode.Add(pair.Key);
    }
}

int sum = eNumbers.Sum();
double average = eNumbers.Average();

int middle1 = eNumbers[4];
int middle2 = eNumbers[5];
double median = (middle1 + middle2) / 2.0;

Console.WriteLine("The Sum of all numbers: ");
Console.WriteLine($"{sum}");
Console.WriteLine("The Average of all numbers: ");
Console.WriteLine($"{average}");
Console.WriteLine("The median of all numbers: " + median);
Console.WriteLine($"The mode: {string.Join(",",mode)}");
