using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.TrainingFiles.Chapter_11_Inverse_Problems
{
    internal class Section_04_Nonlinear_Inverse_Problems_and_Parameter_Identification
    {
        public static void Run()
        {
            /// <BookContent>
            ///
            /// <header 2> 4. Nonlinear Inverse Problems and Parameter Identification </header>
            ///
            /// When the forward physics :math:`\mathcal{G}(m)` depends nonlinearly on the unknown model parameters :math:`m \in \mathbb{R}^p`, the inverse problem becomes a regularized nonlinear optimization problem:
            /// <math>
            ///     \min_{m \in \mathcal{C}} \; \Phi(m) = \frac{1}{2} \|\mathcal{G}(m) - d_{\text{obs}}\|_2^2 + \frac{\lambda^2}{2} \|L(m - m_{\text{prior}})\|_2^2
            /// </math>
            /// where :math:`\mathcal{C}` encodes physical constraints (such as positivity :math:`m_i > 0` or upper/lower engineering bounds).
            ///
            /// Mathematical Foundation
            ///
            /// **1. Gauss-Newton and Levenberg-Marquardt Iteration**
            /// Linearizing the residual :math:`r(m) = \mathcal{G}(m) - d_{\text{obs}}` around the current iterate :math:`m_k` using the **sensitivity (Jacobian) matrix** :math:`J_{ij}(m_k) = \frac{\partial \mathcal{G}_i}{\partial m_j}(m_k)`:
            /// <math>
            ///     \mathcal{G}(m_k + \Delta m) \approx \mathcal{G}(m_k) + J_k \Delta m
            /// </math>
            /// yields the regularized Gauss-Newton step update:
            /// <math>
            ///     \left(J_k^T J_k + \lambda^2 L^T L + \mu_k I\right) \Delta m = -J_k^T r(m_k) - \lambda^2 L^T L (m_k - m_{\text{prior}})
            /// </math>
            /// where :math:`\mu_k \ge 0` is the Levenberg-Marquardt trust-region damping parameter.
            ///
            /// **2. Parameter Identifiability and Collinearity**
            /// Even in low-dimensional nonlinear models, two parameters may trade off against one another (e.g., product :math:`k \cdot h` in reservoir transmissibility or pre-exponential factor and activation energy in Arrhenius kinetics).
            /// Inspecting the singular values of the sensitivity matrix :math:`J(m^*)` reveals unidentifiable parameter combinations corresponding to near-zero singular values.
            ///
            /// ---
            ///
            /// <header 3> Applied Examples </header>
            ///
            /// <example 1> Regularized Nonlinear Curve Inversion via Augmented Lsqcurvefit
            /// By stacking the prior penalty vector :math:`\lambda L (m - m_{\text{prior}})` onto the data residual vector, SepalSolver's ``Lsqcurvefit`` solves regularized nonlinear inverse problems directly:
            ///
            /// <code>
            {
                // Synthetic data from damped oscillatory model: y(t) = m0 * exp(-m1 * t) * cos(m2 * t)
                ColVec tData = Linspace(0, 5, 40);
                ColVec mTrue = [3.0, 0.6, 4.0];
                ColVec noise = Randn(40);
                ColVec yObs = mTrue[0] * Exp(-mTrue[1] * tData).Times(Cos(mTrue[2] * tData)) + 0.08 * noise;

                ColVec mPrior = [2.5, 0.5, 3.8];
                double lambda = 0.2;

                // Augmented forward model returning [G(m); lambda * (m - mPrior)]
                Func<ColVec, ColVec, ColVec> augModel = (m, t) =>
                {
                    ColVec pred = m[0] * Exp(-m[1] * t).Times(Cos(m[2] * t));
                    ColVec reg = lambda * (m - mPrior);
                    return Vcat(pred, reg);
                };

                ColVec yAug = Vcat(yObs, Zeros(3));
                ColVec lb = [0.0, 0.0, 0.1];
                ColVec ub = [10.0, 5.0, 15.0];

                var Output = Lsqcurvefit(augModel, [1.5, 0.2, 3.0], tData, yAug, lb:lb, ub:ub);
                ColVec mEst = Output.x;
                Console.WriteLine($"Estimated parameters: [{mEst[0]:F3}, {mEst[1]:F3}, {mEst[2]:F3}]");

                ColVec yFit = mEst[0] * Exp(-mEst[1] * tData).Times(Cos(mEst[2] * tData));
                Plot(tData, yObs, "ko");
                HoldOn();
                Plot(tData, yFit, "r-");
                Legend(["Noisy Observations", "Regularized Fit"]);
                Title("Regularized Nonlinear Parameter Identification");
                HoldOff();
            }
            /// </code>
            /// </example>
            ///
            /// <example 2> Cross-Well Seismic Travel-Time Tomography (Constrained Fmincon)
            /// Invert acoustic slowness :math:`s_j = 1 / v_j` across a :math:`4 \times 4` subsurface grid (16 cells) from 20 straight-ray travel-time measurements :math:`t_i = \sum_{j=1}^{16} L_{ij} s_j` subject to physical velocity bounds and smoothness regularization:
            ///
            /// <code>
            {
                int nRays = 20, nCells = 16;
                Matrix ray = Randn(nRays, nCells);
                Matrix L_ray = Abs(ray) * 15.0;               // Ray path lengths in meters
                ColVec sTrue = Repmat(4.0e-4, nCells);        // Background 2500 m/s
                sTrue[5] = 6.5e-4; sTrue[6] = 6.5e-4;         // Low-velocity anomaly zone
                ColVec noise = Randn(nRays);
                ColVec tObs = L_ray * sTrue + 1e-4 * noise;

                double lam = 1e-2;
                Func<ColVec, double> misfit = s =>
                    0.5 * Pow((L_ray * s - tObs).Norm(), 2) + 0.5 * lam * Pow((s - 4.0e-4).Norm(), 2);

                ColVec lb = Repmat(1.5e-4, nCells),
                       ub = Repmat(1.0e-3, nCells),
                       sInit = Repmat(4.0e-4, nCells);
                var Output = Fmincon(misfit, sInit, lb: lb, ub: ub);
                ColVec sInv = Output.x;
                Console.WriteLine($"Anomaly cell 5 slowness: {sInv[5]:E3} s/m (true: 6.500E-04)");
            }
            /// </code>
            /// </example>
            ///
            /// <example 3> MultiZone History Matching.
            /// Here is an example of history matching a multi-zone reservoir permeability model using ``Lsqcurvefit`` with PDE forward modeling via ``Pdepe``:
            /// 
            /// <code>
            {
                double[] HermiteFun(double[] x, double[] y, double[] xq)
                {
                    var N = Enumerable.Range(0, x.Length - 2);
                    double[] dy = [(y[1] - y[0]) / (x[1] - x[0]),
            ..N.Select(n=>(y[n+2] - y[n]) / (x[n+2] - x[n])),
                       (y[^1] - y[^2]) / (x[^1] - x[^2])];
                    double[] yq = new double[xq.Length];
                    int j = 1;
                    for (int i = 0; i < xq.Length; i++)
                    {
                        while (xq[i] > x[j]) j++;

                        double x0 = x[j - 1], x1 = x[j], y0 = y[j - 1], y1 = y[j], m0 = dy[j - 1], m1 = dy[j];
                        double dx = x1 - x0, t = (xq[i] - x0) / dx, t2 = t * t, t3 = t2 * t;

                        double h00 = 2 * t3 - 3 * t2 + 1,
                               h10 = t3 - 2 * t2 + t,
                               h01 = -2 * t3 + 3 * t2,
                               h11 = t3 - t2;
                        yq[i] = h00 * y0 + h10 * dx * m0 + h01 * y1 + h11 * dx * m1;
                    }
                    return yq;
                }

                ColVec ReservoirSimulator(ColVec Perm, ColVec indvar)
                {
                    double L = 500;
                    ColVec x = Linspace(0, L, 5);
                    double dx = L / 4;
                    double pref = 1.00;
                    double ct = 1e-5;
                    double BHP = 100;
                    double alpha = 8.527e-3; // Metric Darcy unit conversion (mD, cP, bar, m, days)

                    double[] Porosity = [0.25, 0.23, 0.24, 0.21];
                    double K(double x) => Perm[Min(3, (int)(x / dx))];
                    double Phi(double x) => Porosity[Min(3, (int)(x / dx))];
                    double Mu(double p) => 2.02 * (1 + 1e-6 * (p - pref));
                    ColVec t = Linspace(0, 5, 11); // Time output points: 0 to 10 days

                    (ColVec T, Matrix P) = Pdepe(
                        m: 0, // Cartesian geometry
                        pdefun: (x, t, p, dpdx) => (Phi(x) * ct, alpha * K(x) / Mu(p) * dpdx, 0),
                        icfun: x => 300, // Initial reservoir pressure: 300 bar
                        bcfun: (xl, pl, xr, pr, t) => (pl - BHP, 0, 0, 1), // Left: P = 100 bar; Right: no-flow (dp/dx = 0)
                        x: x,
                        t: t);

                    return Vcat(P[.., 1],  // Pressure at x = 125 m (bar)
                                P[.., 3]); // Pressure at x = 375 m (bar)
                }
                rgnseed = 96;
                ColVec Permeability = [250, 270, 130, 270];
                double noiseStd = 1.0; // Measurement noise std dev in bar
                ColVec indvar = Linspace(0, 21, 22);
                ColVec Noise = Randn(22);
                ColVec MeasuredPressure = ReservoirSimulator(Permeability, indvar) + noiseStd * Noise;
                var opts = OptimSet(Display: true);
                var output = Lsqcurvefit(ReservoirSimulator, Repmat(100, 4), indvar, MeasuredPressure,
                    null, null, Repmat(5, 4), Repmat(500, 4), opts);

                double[] t = [.. indvar[..11]],
                    y = [.. output.y_hat[..11]],
                    tq = Linspace(t[0], t[^1]);

                Subplot(2, 1, 0);
                Scatter(t, MeasuredPressure[..11], "fob", 10); HoldOn();
                Plot(tq, HermiteFun(t, y, tq), Linewidth: 3);
                Title("Reservoir Pressure Data at 125m");
                Subplot(2, 1, 1);
                y = [.. output.y_hat[11..]];
                Scatter(t, MeasuredPressure[11..], "fob", 10); HoldOn();
                Plot(tq, HermiteFun(t, y, tq), Linewidth: 3);
                Title("Reservoir Pressure Data at 375m");
                SaveAs("HistoryMatching.png", 600, 800);
            }
            /// </code>
            /// </example>
            /// </BookContent>
        }
    }
}
