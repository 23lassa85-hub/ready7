using System;
using System.Collections.Generic;

Random rand = new Random();
List<double> source = new List<double>();
List<double> big = new List<double>();
List<double> small = new List<double>();

for (int i = 0; i < 13; i++)
{
    source.Add(rand.NextDouble() * 100 - 50);
    Console.Write($"{source[i]:F2} ");
}

foreach (double item in source)
{
    if (Math.Abs(item) > 5)
    {
        big.Add(item);
        Console.Write($"{item:F2} ");
    }
    else
    {
        small.Add(item);
        Console.Write($"{item:F2} ");
    }
}

double s1 = 0;
foreach (double item in big)
    s1 += item;

double s2 = 0;
foreach (double item in small)
    s2 += item;

Console.WriteLine($"s1={s1:F2} s2={s2:F2}");

if (s1 > s2)
    Console.WriteLine("Больше сумма в первом массиве");
else
    Console.WriteLine("Больше сумма во втором массиве");
