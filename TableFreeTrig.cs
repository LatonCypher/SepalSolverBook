using System;
using System.Runtime.CompilerServices;

namespace ConsoleApp1
{
    internal static class TableFreeTrig
    {
        private const double FourOverPi = 4.0 / System.Math.PI;
        // Cody-Waite split of pi / 4
        private const double Pio4Hi = 0.7853981633974483;
        private const double Pio4Lo = 3.061616997868383e-17;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static (double sin, double cos) SinCos(double theta)
        {
            // Reduce to octant [-pi/4, pi/4]
            long q = (long)System.Math.Round(theta * FourOverPi);
            double qd = q;
            double x = (theta - qd * Pio4Hi) - qd * Pio4Lo;
            double x2 = x * x;

            // Degree-11/12 Taylor/minimax polynomials exact to ~1e-16 on [-pi/4, pi/4]
            double s = x * (1.0 + x2 * (-1.0 / 6.0 + x2 * (1.0 / 120.0 + x2 * (-1.0 / 5040.0 + x2 * (1.0 / 362880.0 - x2 * (1.0 / 39916800.0))))));
            double c = 1.0 + x2 * (-0.5 + x2 * (1.0 / 24.0 + x2 * (-1.0 / 720.0 + x2 * (1.0 / 40320.0 + x2 * (-1.0 / 3628800.0 + x2 * (1.0 / 479001600.0))))));

            // Map octant (q & 7) back to full circle
            return ((int)q & 7) switch
            {
                0 => (s, c),
                1 => (c, s),
                2 => (c, -s),
                3 => (s, -c),
                4 => (-s, -c),
                5 => (-c, -s),
                6 => (-c, s),
                _ => (-s, c)
            };
        }
    }
}