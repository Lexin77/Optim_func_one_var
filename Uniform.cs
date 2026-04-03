using System;

namespace Optim_func_one_var
{
    /// <summary>
    /// Uniform search optimization algorithm for finding the minimum of a function.
    /// </summary>
    public static class Uniform
    {
        /// <summary>
        /// Finds the minimum of a function using uniform search method.
        /// </summary>
        /// <param name="func">The function to optimize.</param>
        /// <param name="a">Start boundary.</param>
        /// <param name="b">End boundary.</param>
        /// <param name="N">Number of nodes for uniform grid.</param>
        /// <param name="epsX">Tolerance for x.</param>
        /// <param name="epsY">Tolerance for function value.</param>
        /// <returns>OptimizationResult containing minimum value and approximate x.</returns>
        public static OptimizationResult Optimize(Func<double, double> func, int a, int b, int N, double epsX, double epsY)
        {
            double currentLeft = a;
            double currentRight = b;
            double delta = currentRight - currentLeft;
            double xApprox = (currentLeft + currentRight) / 2;

            while (true)
            {
                double currentValue = func(xApprox);

                // Build uniform grid
                double[] x = new double[N + 1];
                x[0] = currentLeft;
                for (int i = 1; i <= N - 1; i++)
                {
                    x[i] = currentLeft + (i * delta / N);
                }
                x[N] = currentRight;

                // Calculate function values at grid points
                double[] f = new double[N + 1];
                f[0] = func(x[0]);
                for (int i = 1; i <= N - 1; i++)
                {
                    f[i] = func(x[i]);
                }
                f[N] = func(x[N]);

                // Find minimum
                double min = f.Min();
                int minIndex = Array.IndexOf(f, min);

                // Update boundaries
                currentLeft = x[minIndex - 1];
                currentRight = x[minIndex + 1];
                delta = currentRight - currentLeft;
                xApprox = (currentLeft + currentRight) / 2;

                double nextValue = func(xApprox);

                // Check stopping conditions
                if ((delta / 2 <= epsX) && (nextValue - currentValue <= epsY))
                {
                    break;
                }
            }

            return new OptimizationResult(func(xApprox), xApprox);
        }
    }
}
