using System;

namespace Optim_func_one_var
{
    /// <summary>
    /// Dichotomy (bisection) optimization algorithm for finding the minimum of a function.
    /// </summary>
    public static class Dichotomy
    {
        /// <summary>
        /// Finds the minimum of a function using dichotomy method.
        /// </summary>
        /// <param name="func">The function to optimize.</param>
        /// <param name="a">Start boundary.</param>
        /// <param name="b">End boundary.</param>
        /// <param name="epsX">Tolerance for x.</param>
        /// <param name="epsY">Tolerance for function value.</param>
        /// <param name="delta">Minimum search interval offset.</param>
        /// <returns>OptimizationResult containing minimum value and approximate x.</returns>
        public static OptimizationResult Optimize(Func<double, double> func, int a, int b, double epsX, double epsY, double delta)
        {
            double currentLeft = a;
            double currentRight = b;
            double xApprox = (currentLeft + currentRight) / 2;

            while (true)
            {
                double currentValue = func(xApprox);

                double xLeft = xApprox - delta / 2;
                double xRight = xApprox + delta / 2;

                double fLeft = func(xLeft);
                double fRight = func(xRight);

                if (fLeft < fRight)
                {
                    currentRight = xRight;
                }
                else
                {
                    currentLeft = xLeft;
                }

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
