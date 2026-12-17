using SepalSolver;
using static CSharpMath.Rendering.Text.TextAtom;
using static SepalSolver.Math;

namespace ConsoleApp1.TrainingFiles.Chapter_09_Numerical_Optimization
{
    public class Section_03_NonLinear_Optimization
    {
        public static void Run()
        {
            /// <BookContent>
            /// Nonlinear optimization (also known as nonlinear programming, or NLP) deals with the problem of finding an optimal input vector :math:`x \in \mathbb{R}^n` that minimizes or maximizes an objective function subject to a set of equality and inequality constraints, where at least one of the functions involved is nonlinear.
            /// 
            /// <header 2> Mathematical Formulation </header>
            /// The canonical minimization formulation of a nonlinear optimization problem is defined as:
            /// <math>
            ///     \min_{x \in \mathbb{R}^n} f(x)
            /// </math>
            /// 
            /// <math>
            ///     g_i(x) \le 0, \quad i = 1, \dots, m
            /// </math>
            /// 
            /// <math>
            ///     h_j(x) = 0, \quad j = 1, \dots, p
            /// </math>
            /// 
            /// where:
            ///
            /// * :math:`f: \mathbb{R}^n \to \mathbb{R}` is the objective function.
            /// * :math:`g_i: \mathbb{R}^n \to \mathbb{R}` are the inequality constraint functions.
            /// * :math:`h_j: \mathbb{R}^n \to \mathbb{R}` are the equality constraint functions.
            /// * :math:`\Omega = \{x \in \mathbb{R}^n \mid g_i(x) \le 0, \; h_j(x) = 0\}` defines the feasible region.
            /// 
            /// The sepalsolver library provides a suite of optimization algorithms for solving nonlinear optimization problems, 
            /// including gradient-based methods, derivative-free methods, and global optimization techniques.
            /// 
            /// <example 1> Rosenbrook funcion with constraint 
            /// 
            /// The goal is to find the parameter vector :math:`\mathbf{x} = [x_0, x_1]^T` that 
            /// minimizes the non - convex Rosenbrock objective function:
            /// 
            /// <math>
            /// \min_{\mathbf{ x} } f(x_0, x_1) = 100(x_1 - x_0 ^ 2) ^ 2 + (1 - x_0) ^ 2
            /// </math>
            /// 
            /// subject to the non-linear inequality constraint restricting the domain to the unit disk:
            /// <math>
            /// g(\mathbf{ x}) = x_0 ^ 2 + x_1 ^ 2 - 1 \le 0
            /// </math>
            /// 
            /// * **Initial Guess**: 
            /// :math:`\mathbf{ x}_0 = (0, 0)`
            /// 
            /// <code>
            {
                static double fun(ColVec x) => 100 * Pow(x[1] - x[0] * x[0], 2) + Pow(1 - x[0], 2);
                static ColVec Ineq(ColVec x) => Pow(x[0], 2) + Pow(x[1], 2) - 1;
                ColVec x0 = [0, 0];
                var result = Fmincon(fun, x0, Ineq);
                Console.WriteLine($"x = {result.x.T}");
            }
            /// </code>
            /// </example>
            /// 
            /// 
            /// <example 2> Rosenbrook funcion with constraint, Lower and Upperbound
            /// 
            /// <code>
            {
                // Define the quadratic objective function
                static double fun(ColVec x) => 100 * Pow(x[1] - x[0] * x[0], 2) + Pow(1 - x[0], 2);

                // Define Inequality constraint
                static ColVec Ineq(ColVec x) => Pow(x[0] - 0.333, 2) + Pow(x[1] - 0.333, 2) - 0.11111;

                ColVec lb = [0.0, 0.2], ub = [0.5, 0.8], x0 = [0.25, 0.25];

                // Solve the optimization problem
                var result = Fmincon(fun, x0, Ineq, null, lb, ub);
                Console.WriteLine($"x = {result.x.T}");
            }
            /// </code>
            /// </example>
            /// 
            /// 
            /// <example 3> Rosenbrock function with constraint 
            ///
            /// The goal is to find the parameter vector :math:`\mathbf{x} = [x_0, x_1]^T` that
            /// minimizes the non-convex Rosenbrock objective function:
            ///
            /// <math>
            ///     \min_{\mathbf{x}} f(x_0, x_1) = 100(x_1 - x_0^2)^2 + (1 - x_0)^2
            /// </math>
            ///
            /// subject to the non-linear inequality constraint restricting the domain to the unit disk:
            ///
            /// <math>
            ///     g(\mathbf{x}) = x_0^2 + x_1^2 - 1 \le 0
            /// </math>
            ///
            /// * Initial Guess: :math:`\mathbf{x}_0 = (0, 0)`
            ///
            /// <code>
            {
                // Define the objective function
                static double fun(ColVec x) => 100 * Pow(x[1] - x[0] * x[0], 2) + Pow(1 - x[0], 2);
                // Define Inequality constraint
                static ColVec Ineq(ColVec x) => Pow(x[0], 2) + Pow(x[1], 2) - 1;
                ColVec x0 = [0, 0];
                var result = Fmincon(fun, x0, Ineq);
                Console.WriteLine($"x = {result.x.T}");
            }
            /// </code> 
            /// </example>
            ///
            /// <example 4> Rosenbrock function with constraint, Lower and Upperbound </example>
            ///
            /// Minimizes the Rosenbrock objective subject to a shifted circular inequality constraint combined with explicit lower (lb) and upper (ub) parameter boundaries:
            ///
            /// <math>
            ///     g(\mathbf{x}) = (x_0 - 0.333)^2 + (x_1 - 0.333)^2 - 0.11111 \le 0
            /// </math>
            ///
            /// <math>
            ///     0.0 \le x_0 \le 0.5, \quad 0.2 \le x_1 \le 0.8
            /// </math>
            /// 
            ///
            /// <code>
            {
                // Define the objective function
                static double fun(ColVec x) => 100 * Pow(x[1] - x[0] * x[0], 2) + Pow(1 - x[0], 2);
                // Define Inequality constraint
                static ColVec Ineq(ColVec x) => Pow(x[0] - 0.333, 2) + Pow(x[1] - 0.333, 2) - 0.11111;

                ColVec lb = [0.0, 0.2], ub = [0.5, 0.8], x0 = [0.25, 0.25];

                // Solve the constrained optimization problem
                var result = Fmincon(fun, x0, Ineq, null, lb, ub);
                Console.WriteLine($"x = {result.x.T}");
            }
            /// </code>
            /// </example>
            /// 
            /// 
            /// <example 5> Unconstrained Derivative-Free Optimization with Fminsearch 
            ///
            /// When gradient information is unavailable or the objective is non-differentiable, optimzation can still be performed using Fminsearch.
            /// 
            /// Fminsearch uses the Nelder-Mead Simplex algorithm to locate the unconstrained global minimum at :math:`\mathbf{x}^* = (1, 1)` where :math:`f(\mathbf{x}^*) = 0`.
            ///
            /// * Initial Guess: :math:`\mathbf{x}_0 = (-1.2, 1.0)`
            ///
            /// <code>
            {
                // Define unconstrained objective function
                static double fun(ColVec x) => 100 * Pow(x[1] - x[0] * x[0], 2) + Pow(1 - x[0], 2);
                ColVec x0 = [-1.2, 1.0];

                // Solve using Nelder-Mead direct search
                var result = Fminsearch(fun, x0);
                Console.WriteLine($"x = {result.x.T}");
            }
            /// </code>
            /// </example>
            /// 
            /// <example 6> Global Stochastic Optimization with Genetic Algorithm 
            ///
            /// For non-convex or multimodal objective functions where gradient-based solvers risk getting trapped in local minima, the Genetic Algorithm (GA) uses population-based operators to explore bounded search spaces without requiring an initial guess.
            ///
            /// <math>
            ///     -2.0 \le x_0 \le 2.0, \quad -2.0 \le x_1 \le 2.0
            /// </math>
            ///
            /// <code>
            {
                // Define the objective function
                static double fun(ColVec x) => 100 * Pow(x[1] - x[0] * x[0], 2) + Pow(1 - x[0], 2);

                ColVec lb = [-2.0, -2.0], ub = [2.0, 2.0];

                // Configure GA options

                var opts = OptimSet(
                    Display: true,
                    PopulationSize: 80,
                    MaxIter: 150,
                    MaxFunEvals: 80 * 150,
                    MaxStallGenerations: 30,
                    FuncTol: 1e-6
                );

                var (xBest, isConverged, fval, ineq, eq) = Ga(fun,lb, ub,   options: opts);

                // Solve for global minimum within bounds
                Console.WriteLine($"\nConverged: {isConverged}");
                Console.WriteLine($"Best x:    [{xBest[0]:F6}, {xBest[1]:F6}]  (Exact: [1, 1])");
                Console.WriteLine($"Best f(x): {fval:F6}                 (Exact: 0)");
                
            }
            /// </code>
            /// </example>
            /// 
            ////// <example 7> Constrained Global Optimization with Genetic Algorithm
            ///
            /// When optimization variables are subject to nonlinear inequality constraints
            /// g(x) &lt;= 0, the Genetic Algorithm (GA) enforces feasibility via direct
            /// constraint-domination ranking—evaluating the objective only on feasible
            /// candidates and driving the population toward the active constraint boundary
            /// without requiring derivatives or penalty-weight tuning.
            ///
            /// <math>
            ///     \min_{x_0, x_1} \; (x_0 - 2)^2 + (x_1 - 1)^2
            /// </math>
            /// <math>
            ///     g_0(x) = x_0^2 + x_1^2 - 1 \le 0, \quad g_1(x) = x_0 - 2x_1^2 - 0.5 \le 0
            /// </math>
            /// <math>
            ///     -2.0 \le x_0 \le 3.0, \quad -2.0 \le x_1 \le 3.0
            /// </math>
            ///
            /// <code>
            {
                // Define the objective function: squared distance to (2, 1)
                static double fun(ColVec x) => Pow(x[0] - 2.0, 2) + Pow(x[1] - 1.0, 2);

                // Define nonlinear inequality constraints: g(x) <= 0
                static ColVec funInEq(ColVec x) =>
                [
                    x[0] * x[0] + x[1] * x[1] - 1.0,      // Inside unit circle
                    x[0] - 2.0 * x[1] * x[1] - 0.5        // Left of parabola
                ];

                ColVec lb = [-2.0, -2.0], ub = [3.0, 3.0];

                // Configure GA options
                var opts = OptimSet(
                    Display: true,
                    PopulationSize: 80,
                    MaxIter: 150,
                    MaxFunEvals: 80 * 150,
                    MaxStallGenerations: 30,
                    FuncTol: 1e-6
                );

                // Solve for constrained global minimum within bounds
                var (xBest, isConverged, fval, ineq, eq) = Ga(
                    fun,
                    lb,
                    ub,
                    funInEq: funInEq,
                    options: opts
                );

                Console.WriteLine($"\nConverged: {isConverged}");
                Console.WriteLine($"Best x:    [{xBest[0]:F6}, {xBest[1]:F6}]  (Exact: [0.894427, 0.447214])");
                Console.WriteLine($"Best f(x): {fval:F6}                 (Exact: 1.527864)");
                Console.WriteLine($"g0(x):     {ineq[0]:E3}  (<= 0)");
                Console.WriteLine($"g1(x):     {ineq[1]:E3}  (<= 0)");
            }
            /// </code>
            /// </example>
            ///
            /// </BookContent>

        }
    }
}
