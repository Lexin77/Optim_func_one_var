using System;

namespace Optim_func_one_var
{
    /// <summary>
    /// Golden section search optimization algorithm for finding the minimum of a function.
    /// </summary>
    public static class GoldenSection
    {
        // Golden ratio constant (approximately 1.618)
        private const double GoldenRatio = 1.618033988749895;

        /// <summary>
        /// Finds the minimum of a function using golden section search method.
        /// </summary>
        /// <param name="func">The function to optimize.</param>
        /// <param name="a">Start boundary.</param>
        /// <param name="b">End boundary.</param>
        /// <param name="epsX">Tolerance for x.</param>
        /// <param name="epsY">Tolerance for function value.</param>
        /// <returns>OptimizationResult containing minimum value and approximate x.</returns>
        public static OptimizationResult Optimize(Func<double, double> func, int a, int b, double epsX, double epsY)
        {
            double currentLeft = a;
            double currentRight = b;
            double xApprox = (currentLeft + currentRight) / 2;

            while (true)
            {
                double delta = currentRight - currentLeft;
                double currentValue = func(xApprox);

                // Calculate new points using golden ratio
                double xLeft = currentRight - delta / (GoldenRatio * GoldenRatio);
                double xRight = currentLeft + delta / GoldenRatio;

                double yLeft = func(xLeft);
                double yRight = func(xRight);

                // Compare function values and update interval boundaries
                if (yLeft < yRight)
                {
                    currentRight = xRight;
                }
                else
                {
                    currentLeft = xLeft;
                }

                // Update approximation
                xApprox = (currentLeft + currentRight) / 2;
                double nextValue = func(xApprox);

                // Check stopping conditions
                if ((currentRight - currentLeft <= epsX) && (Math.Abs(nextValue - currentValue) <= epsY))
                {
                    break;
                }
            }

            return new OptimizationResult(func(xApprox), xApprox);
        }
    }
}
