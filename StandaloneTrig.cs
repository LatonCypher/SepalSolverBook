using System;
using System.Runtime.CompilerServices;

namespace ConsoleApp1
{
    internal static class StandaloneTrig
    {
        private const double Pi = 3.14159265358979323846;
        private const int Steps = 1024;
        private const int Mask = Steps - 1;
        private const double InvStep = Steps / (Pi * 0.5);

        // Cody-Waite two-part split of pi / 2048
        private const double StepHi = 0.0015339807878856412;
        private const double StepLo = 2.9788656293933177e-20;

        private static readonly double[] Table = BuildTableFromScratch();

        private static double[] BuildTableFromScratch()
        {
            double h = (Pi * 0.5) / Steps;
            double h2 = h * h;

            // Single-step sin(h) and cos(h) via Taylor series (exact to full IEEE-754 double precision)
            double sh = h * (1.0 + h2 * (-1.0 / 6.0 + h2 * (1.0 / 120.0 - h2 * (1.0 / 5040.0))));
            double ch = 1.0 + h2 * (-0.5 + h2 * (1.0 / 24.0 - h2 * (1.0 / 720.0)));

            double[] t = new double[(Steps + 1) * 2];
            double s = 0.0;
            double c = 1.0;

            for (int i = 0; i <= Steps; i++)
            {
                t[2 * i] = s;
                t[2 * i + 1] = c;

                // Angle-addition step
                double sNext = s * ch + c * sh;
                double cNext = c * ch - s * sh;

                // Sqrt-free Newton unit-circle projection to prevent drift
                double invNorm = 0.5 * (3.0 - (sNext * sNext + cNext * cNext));
                s = sNext * invNorm;
                c = cNext * invNorm;
            }

            // Enforce exact endpoint at pi/2
            t[2 * Steps] = 1.0;
            t[2 * Steps + 1] = 0.0;
            return t;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static (double sin, double cos) SinCos(double theta)
        {
            long k = (long)System.Math.Round(theta * InvStep);
            double kd = k;
            double x = (theta - kd * StepHi) - kd * StepLo;
            double x2 = x * x;

            double cx = 1.0 + x2 * (-0.5 + x2 * (1.0 / 24.0));
            double sx = x * (1.0 + x2 * ((-1.0 / 6.0) + x2 * (1.0 / 120.0)));

            int idx = (int)(k & Mask) << 1;
            double[] tab = Table;
            double s0 = tab[idx];
            double c0 = tab[idx + 1];

            double s = s0 * cx + c0 * sx;
            double c = c0 * cx - s0 * sx;

            return ((int)(k >> 10) & 3) switch
            {
                0 => (s, c),
                1 => (c, -s),
                2 => (-s, -c),
                _ => (-c, s)
            };
        }
    }
}