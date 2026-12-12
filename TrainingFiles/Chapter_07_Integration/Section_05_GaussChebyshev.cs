using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.TrainingFiles.Chapter_07_Integration
{
    internal class Section_05_GaussChebyshev
    {
        public static void Run()
        {
            /// <BookContent>
            ///
            /// Gauss-Chebyshev Quadrature provides specialized closed-form integration rules on :math:`[-1, 1]` for integrands weighted by square-root boundary terms.
            /// SepalSolver implements both variants: **GaussChebf** (first kind, weight :math:`(1 - x^2)^{-1/2}` for inverse square-root endpoint singularities) and **GaussChebg** (second kind, weight :math:`\sqrt{1 - x^2}` for semicircular weights).
            ///
            /// Mathematical Foundation
            ///
            /// **1. Gauss-Chebyshev of the First Kind (``GaussChebf``)**
            /// Evaluates integrals with inverse square-root endpoint singularities over :math:`[-1, 1]`:
            /// <math>
            ///     \int_{-1}^{1} \frac{f(x)}{\sqrt{1 - x^2}} \, dx \approx \sum_{i=1}^{n} w_i f(x_i)
            /// </math>
            /// The nodes :math:`x_i` are the roots of the Chebyshev polynomial of the first kind :math:`T_n(x)`, with uniform weights:
            /// <math>
            ///     x_i = \cos\left(\frac{(2i - 1)\pi}{2n}\right), \qquad w_i = \frac{\pi}{n}, \qquad i = 1, 2, \dots, n
            /// </math>
            ///
            /// **2. Gauss-Chebyshev of the Second Kind (``GaussChebg``)**
            /// Evaluates integrals weighted by :math:`\sqrt{1 - x^2}` over :math:`[-1, 1]`:
            /// <math>
            ///     \int_{-1}^{1} \sqrt{1 - x^2}\, f(x) \, dx \approx \sum_{i=1}^{n} w_i f(x_i)
            /// </math>
            /// The nodes :math:`x_i` are the roots of the Chebyshev polynomial of the second kind :math:`U_n(x)`:
            /// <math>
            ///     x_i = \cos\left(\frac{i\pi}{n + 1}\right), \qquad w_i = \frac{\pi}{n + 1} \sin^2\left(\frac{i\pi}{n + 1}\right), \qquad i = 1, 2, \dots, n
            /// </math>
            ///
            /// Both :math:`n`-point rules integrate polynomials :math:`f(x)` of degree up to :math:`2n - 1` exactly under their respective weight functions.
            ///
            /// ---
            ///
            /// <header 3> Applied Examples </header>
            ///
            /// <example 1> Singular Weight Normalization (First Kind)
            /// Evaluate
            /// <math>
            ///     \int_{-1}^{1} \frac{1}{\sqrt{1 - x^2}} \, dx
            /// </math>
            ///
            /// <code>
            {
                var I = GaussChebf(x => 1.0);
                Console.WriteLine($"I = {I:F6}");
            }
            /// </code>
            ///
            /// Exact Analytical Result:
            /// <math>
            ///     \left[ \arcsin(x) \right]_{-1}^{1} = \pi \approx 3.141593
            /// </math>
            /// </example>
            ///
            /// <example 2> Bessel Function Integral Representation (First Kind)
            /// Evaluate
            /// <math>
            ///     \int_{-1}^{1} \frac{\cos(x)}{\sqrt{1 - x^2}} \, dx
            /// </math>
            ///
            /// <code>
            {
                var I = GaussChebf(x => Cos(x));
                Console.WriteLine($"I = {I:F6}");
            }
            /// </code>
            ///
            /// Exact Analytical Result:
            /// <math>
            ///     \pi J_0(1) \approx 2.403939
            /// </math>
            ///
            /// Demonstrates spectral convergence on smooth oscillatory integrands multiplied by singular Chebyshev weights.
            /// </example>
            ///
            /// <example 3> Semicircular Area and Moment Integral (Second Kind)
            /// Evaluate
            /// <math>
            ///     \int_{-1}^{1} \sqrt{1 - x^2}\, x^2 \, dx
            /// </math>
            ///
            /// <code>
            {
                var I = GaussChebg(x => x * x);
                Console.WriteLine($"I = {I:F6}");
            }
            /// </code>
            ///
            /// Exact Analytical Result:
            /// <math>
            ///     \frac{\pi}{8} \approx 0.392699
            /// </math>
            ///
            /// Achieved to machine precision with as few as :math:`n = 2` nodes.
            /// </example>
            ///
            /// <example 4> General Interval Singularity Mapping
            /// Evaluate
            /// <math>
            ///     \int_{2}^{6} \frac{x}{\sqrt{(x - 2)(6 - x)}} \, dx
            /// </math>
            ///
            /// <code>
            {
                double a = 2.0, b = 6.0;
                var I = GaussChebf(t => 0.5 * (b - a) * t + 0.5 * (a + b));
                Console.WriteLine($"I = {I:F6}");
            }
            /// </code>
            ///
            /// Exact Analytical Result:
            /// <math>
            ///     4\pi \approx 12.566371
            /// </math>
            ///
            /// Commonly used in 2D boundary element methods, fracture mechanics stress-intensity integrals, and thin-airfoil theory.
            /// </example>
            ///
            /// </BookContent>
        }
    }
}
