using System;

namespace Optim_func_one_var
{
    /// <summary>
    /// Program entry point demonstrating optimization algorithms.
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            // Define the function to optimize
            Func<double, double> myFunction = x => Math.Sqrt(Math.Pow(x, 2) + 9) / 4 + ((5 - x) / 5);

            // Optimization parameters
            const int a = -3;           // Start boundary
            const int b = 8;            // End boundary
            const int N = 10;           // Number of nodes for uniform method
            const double Epsx = 0.05;   // Tolerance for x
            const double Epsy = 0.001;  // Tolerance for function value
            const double Delta = 0.02;  // Minimum search interval for dichotomy method

            // Execute optimization algorithms
            var resultUniform = Uniform.Optimize(myFunction, a, b, N, Epsx, Epsy);
            var resultDichotomy = Dichotomy.Optimize(myFunction, a, b, Epsx, Epsy, Delta);
            var resultFibonacci = Fibonacci.Optimize(myFunction, a, b, Epsx);
            var resultGoldenSection = GoldenSection.Optimize(myFunction, a, b, Epsx, Epsy);

            // Display results
            Console.WriteLine($"Minimum value (Uniform): {resultUniform.MinValue:F6}");
            Console.WriteLine($"Approximate x (Uniform): {resultUniform.MinPoint:F6}");
            Console.WriteLine();
            Console.WriteLine($"Minimum value (Dichotomy): {resultDichotomy.MinValue:F6}");
            Console.WriteLine($"Approximate x (Dichotomy): {resultDichotomy.MinPoint:F6}");
            Console.WriteLine();
            Console.WriteLine($"Minimum value (Fibonacci): {resultFibonacci.MinValue:F6}");
            Console.WriteLine($"Approximate x (Fibonacci): {resultFibonacci.MinPoint:F6}");
            Console.WriteLine();
            Console.WriteLine($"Minimum value (Golden Section): {resultGoldenSection.MinValue:F6}");
            Console.WriteLine($"Approximate x (Golden Section): {resultGoldenSection.MinPoint:F6}");
        }
    }
}
