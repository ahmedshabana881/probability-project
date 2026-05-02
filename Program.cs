// See https://aka.ms/new-console-template for more information
using System;
using System.Linq;

class Program
{
    static void Main()
    {
        int[] data = {115,182,191,31,196,1099,5,172,10,179,83,21,20,21,
                      186,177,195,193,188,199,62,109,105,183,110};

        // Sort data
        Array.Sort(data);
        int n = data.Length;

        // Mean
        double mean = data.Average();

        // Median
        double median;
        if (n % 2 == 0)
            median = (data[n / 2] + data[n / 2 - 1]) / 2.0;
        else
            median = data[n / 2];

        // Mode
        int mode = data.GroupBy(x => x)
                       .OrderByDescending(g => g.Count())
                       .First().Key;

        // Range
        int min = data.First();
        int max = data.Last();
        int range = max - min;

        // Variance
        double sum = 0;
        foreach (var x in data)
        {
            sum += Math.Pow(x - mean, 2);
        }
        double variance = sum / n;

        // Standard Deviation
        double std = Math.Sqrt(variance);

        // Quartiles
        double Q1 = data[n / 4];
        double Q2 = median;
        double Q3 = data[(3 * n) / 4];

        // IQR
        double IQR = Q3 - Q1;

        // Outlier limits
        double lower = Q1 - 1.5 * IQR;
        double upper = Q3 + 1.5 * IQR;

        // Sum of deviations
        double sumDeviation = 0;
        foreach (var x in data)
        {
            sumDeviation += (x - mean);
        }

        // Output
        Console.WriteLine("===== Data Analysis =====\n");

        Console.WriteLine("Mean = " + mean);
        Console.WriteLine("Median = " + median);
        Console.WriteLine("Mode = " + mode);
        Console.WriteLine("Range = " + range);

        Console.WriteLine("\nQuartiles:");
        Console.WriteLine("Q1 = " + Q1);
        Console.WriteLine("Q2 = " + Q2);
        Console.WriteLine("Q3 = " + Q3);

        Console.WriteLine("\nIQR = " + IQR);

        Console.WriteLine("\nVariance = " + variance);
        Console.WriteLine("Standard Deviation = " + std);

        Console.WriteLine("\nSummation of Deviations = " + sumDeviation);

        Console.WriteLine("\nOutliers:");
        foreach (var x in data)
        {
            if (x < lower || x > upper)
                Console.WriteLine(x);
        }

        Console.WriteLine("\n===== End =====");
    }
}
