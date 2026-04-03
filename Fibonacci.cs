using System;

namespace Optim_func_one_var
{
    /// <summary>
    /// Fibonacci search optimization algorithm for finding the minimum of a function.
    /// </summary>
    public static class Fibonacci
    {
        /// <summary>
        /// Calculates the nth Fibonacci number using an iterative approach.
        /// </summary>
        private static int CalculateFibonacci(int n)
        {
            if (n <= 0) return 0;
            if (n == 1) return 1;

            int prev = 0;
            int current = 1;

            for (int i = 2; i <= n; i++)
            {
                int next = prev + current;
                prev = current;
                current = next;
            }

            return current;
        }

        /// <summary>
        /// Finds the minimum of a function using Fibonacci search method.
        /// </summary>
        /// <param name="func">The function to optimize.</param>
        /// <param name="a">Start boundary.</param>
        /// <param name="b">End boundary.</param>
        /// <param name="epsX">Tolerance for x.</param>
        /// <returns>OptimizationResult containing minimum value and approximate x.</returns>
        public static OptimizationResult Optimize(Func<double, double> func, int a, int b, double epsX)
        {
            // Determine the order of Fibonacci number N
            int n = 0;
            while (CalculateFibonacci(n + 2) < (b - a) / (2 * epsX))
            {
                n++;
            }

            double currentLeft = a;
            double currentRight = b;
            double delta = currentRight - currentLeft;

            double xLeft = 0;
            double xRight = 0;
            double yLeft = 0;
            double yRight = 0;

            // Main loop for finding the minimum
            for (int k = 0; k <= n - 2; k++)
            {
                // Calculate new points for comparison
                xLeft = currentRight - delta * CalculateFibonacci(n - 1 - k) / CalculateFibonacci(n - k);
                xRight = currentLeft + delta * CalculateFibonacci(n - 1 - k) / CalculateFibonacci(n - k);

                // Calculate function values at new points
                yLeft = func(xLeft);
                yRight = func(xRight);

                // Compare function values and update interval boundaries
                if (yLeft < yRight)
                {
                    currentRight = xRight;
                }
                else
                {
                    currentLeft = xLeft;
                }

                // Update delta
                delta = currentRight - currentLeft;
            }

            // Second phase
            xRight += epsX;
            yRight = func(xRight);

            if (yLeft < yRight)
            {
                currentRight = xLeft;
            }
            else if (yLeft > yRight)
            {
                currentLeft = xLeft;
            }

            // Calculate approximate minimum point as midpoint of final interval
            double xApprox = (currentLeft + currentRight) / 2;
            return new OptimizationResult(func(xApprox), xApprox);
        }
    }
}
