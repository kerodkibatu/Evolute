using System;

namespace Evolute.Utilities
{
    public static class RandomExtensions
    {
        public static double NextGaussian(this Random random)
        {
            // Box–Muller
            double u1 = 1.0 - random.NextDouble();
            double u2 = random.NextDouble();
            return Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Sin(2.0 * Math.PI * u2);
        }

        public static double NextDouble(this Random random, double min, double max)
        {
            return min + (max - min) * random.NextDouble();
        }

        public static bool NextBool(this Random random, double probabilityTrue = 0.5)
        {
            return random.NextDouble() < probabilityTrue;
        }

        public static int NextSign(this Random random)
        {
            return random.NextDouble() < 0.5 ? -1 : 1;
        }
    }
}


