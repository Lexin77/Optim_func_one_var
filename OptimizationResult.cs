using System;

namespace Optim_func_one_var
{
    /// <summary>
    /// Represents the result of an optimization operation.
    /// </summary>
    public struct OptimizationResult
    {
        public double MinValue { get; set; }
        public double MinPoint { get; set; }

        public OptimizationResult(double minValue, double minPoint)
        {
            MinValue = minValue;
            MinPoint = minPoint;
        }
    }
}
