using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.TrainingFiles.Chapter_11_Inverse_Problems
{
    internal class Section_03_Sparsity_Promoting_and_Total_Variation_Regularization
    {
        public static void Run()
        {
            /// <BookContent>
            ///
            /// <header 2> 3. Sparsity-Promoting and Total Variation Regularization </header>
            ///
            /// Quadratic Tikhonov penalties (:math:`\|L x\|_2^2`) penalize large jumps heavily, which smears sharp discontinuities, edges, and localized spikes across neighboring grid cells.
            /// When the true physical model is **sparse** (such as isolated point sources) or **piecewise constant** (such as geological strata or fault blocks), non-quadratic :math:`L_1` and Total Variation penalties preserve sharp interfaces cleanly.
            ///
            /// Mathematical Foundation
            ///
            /// **1. L₁ Sparsity Regularization (Basis Pursuit Denoising / Lasso)**
            /// Replacing the squared :math:`L_2` norm with the :math:`L_1` norm :math:`\|x\|_1 = \sum_{i=1}^n |x_i|` promotes exact zeros in the recovered parameter vector:
            /// <math>
            ///     x_{L_1} = \arg\min_{x} \left\{ \frac{1}{2}\|A x - b_{\text{obs}}\|_2^2 + \lambda \|x\|_1 \right\}
            /// </math>
            ///
            /// **2. Total Variation (TV) Regularization**
            /// Applying the :math:`L_1` penalty to the discrete spatial gradient :math:`D_1 x` penalizes total jump oscillation without penalizing steepness at a single edge:
            /// <math>
            ///     x_{\text{TV}} = \arg\min_{x} \left\{ \frac{1}{2}\|A x - b_{\text{obs}}\|_2^2 + \lambda \sum_{i=1}^{n-1} \sqrt{(x_{i+1} - x_i)^2 + \beta^2} \right\}
            /// </math>
            /// where :math:`\beta > 0` (e.g., :math:`\beta = 10^{-6}`) is a small Charbonnier smoothing parameter ensuring differentiability at zero jumps.
            ///
            /// **3. Iteratively Reweighted Least Squares (IRLS)**
            /// Both :math:`L_1` and smoothed TV problems can be solved efficiently by solving a sequence of weighted :math:`L_2` Tikhonov subproblems where the diagonal weight matrix :math:`W^{(k)}` updates at each iteration :math:`k`:
            /// <math>
            ///     W_{ii}^{(k)} = \frac{1}{\sqrt{\left(L x^{(k)}\right)_i^2 + \beta^2}}, \qquad
            ///     \left(A^T A + \lambda L^T W^{(k)} L\right) x^{(k+1)} = A^T b_{\text{obs}}
            /// </math>
            ///
            /// ---
            ///
            /// <header 3> Applied Examples </header>
            ///
            /// <example 1> Blocky Layer Reconstruction via Total Variation IRLS
            /// Reconstruct a piecewise-constant layered profile containing sharp step discontinuities from blurred, noisy measurements:
            ///
            /// <code>
            {
                int n = 80;
                ColVec xGrid = Linspace(0, 1, n);
                double h = 1.0 / (n - 1);

                // Build blurring operator A
                Matrix A = Zeros(n, n);
                for (int i = 0; i < n; i++)
                    for (int j = 0; j < n; j++)
                        A[i, j] = h * Exp(-Pow((xGrid[i] - xGrid[j]) / 0.05, 2)) / (0.05 * Sqrt(pi));

                // Piecewise-constant blocky truth
                ColVec xTrue = Zeros(n);
                for (int i = 0; i < n; i++)
                {
                    if (xGrid[i] > 0.2 && xGrid[i] < 0.45) xTrue[i] = 2.0;
                    else if (xGrid[i] >= 0.45 && xGrid[i] < 0.75) xTrue[i] = 0.8;
                }
                ColVec noise = Randn(n);
                ColVec bNoisy = A * xTrue + 0.015 * noise;

                // First-difference operator D1 of size (n-1) x n
                Matrix D1 = Zeros(n - 1, n);
                for (int i = 0; i < n - 1; i++) { D1[i, i] = -1.0; D1[i, i + 1] = 1.0; }

                // Solve TV regularization via 15 iterations of IRLS
                double lambda = 5e-4, beta = 1e-5;
                ColVec xTV = Zeros(n);
                Matrix AtA = A.T * A;
                ColVec Atb = A.T * bNoisy;
                ColVec ones = Ones(n - 1);

                for (int iter = 0; iter < 15; iter++)
                {
                    ColVec dx = D1 * xTV;
                    ColVec w = ones.Div(Sqrt(dx.Pow(2) + beta * beta));
                    Matrix W = Diag(w);
                    xTV = Mldivide(AtA + lambda * (D1.T * W * D1), Atb);
                }

                Plot(xGrid, xTrue, "k--");
                HoldOn();
                Plot(xGrid, xTV, "r-");
                Legend(["True Blocky Profile", "Total Variation (IRLS)"]);
                Title("Edge-Preserving Total Variation Inversion");
                HoldOff();
            }
            /// </code>
            /// </example>
            ///
            /// <example 2> Sparse Impulse Deconvolution via Box-Constrained L₁ Optimization (Fmincon)
            /// Recover sparse non-negative arrival spikes using variable splitting :math:`x \ge 0` inside ``Fmincon``:
            ///
            /// <code>
            {
                int n = 50;
                ColVec xSparseTrue = Zeros(n);
                xSparseTrue[10] = 3.5;
                xSparseTrue[28] = 2.0;
                xSparseTrue[41] = 4.2;

                Matrix A = Randn(30, n);
                A /= Sqrt(30.0);
                ColVec noise = Randn(30);
                ColVec bObs = A * xSparseTrue + 0.05 * noise;

                double lam = 0.15;
                Func<ColVec, double> obj = x => 0.5 * Pow((A * x - bObs).Norm(), 2) + lam * Sum(x);

                // Non-negativity lower bound lb = 0 enforces |x_i| = x_i
                var Output = Fmincon(obj, Zeros(n), lb: Zeros(n));
                ColVec xEst = Output.x;
                Console.WriteLine($"Recovered spike at index 10: {xEst[10]:F3} (true: 3.500)");
                Console.WriteLine($"Recovered spike at index 28: {xEst[28]:F3} (true: 2.000)");
                Console.WriteLine($"Recovered spike at index 41: {xEst[41]:F3} (true: 4.200)");
            }
            /// </code>
            /// </example>
            ///
            /// </BookContent>
        }
    }
}
