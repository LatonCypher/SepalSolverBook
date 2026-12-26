using Typography.OpenFont.Extensions;

namespace ConsoleApp1.TrainingFiles.Chapter_05_Linear_Algebra
{
    public class Section_11_Solution_Of_Sparse_Linear_System
    {
        public static void Run()
        {
            /// <BookContent>
            ///
            /// <header 2> Solution of Sparse Linear Systems </header>
            ///
            /// Solving large sparse linear systems :math:`A x = b` arising from finite-difference discretizations, finite-element meshes, and network graphs requires specialized algorithms that preserve sparsity and avoid :math:`\mathcal{O}(n^3)` dense memory and compute bottlenecks.
            /// SepalSolver provides two complementary solution paradigms: **direct sparse factorizations** paired with fill-reducing graph reorderings, and **Krylov subspace iterative solvers** for large-scale systems.
            ///
            /// Mathematical Foundation
            ///
            /// **1. Direct Sparse Solvers and Fill-In Reordering**
            /// When factoring a sparse matrix :math:`A` via Cholesky (:math:`A = L L^T`) or LU decomposition (:math:`P A = L U`), zero entries inside the sparsity pattern often become nonzero during Gaussian elimination—a phenomenon called **fill-in**.
            /// Applying a symmetric permutation matrix :math:`P` (or permutation index vector :math:`p`) transforms the system to:
            /// <math>
            ///     (P A P^T)(P x) = P b
            /// </math>
            ///
            /// SepalSolver implements two standard graph-theoretic ordering algorithms to minimize bandwidth and fill-in prior to calling ``MakeChol()`` or ``MakeLU()``:
            /// * **Reverse Cuthill-McKee (``Symrcm``):** Reduces the matrix bandwidth, clustering nonzeros tightly around the main diagonal.
            /// * **Symmetric Approximate Minimum Degree (``Symamd``):** Minimizes the total number of nonzeros (fill-in) generated inside the Cholesky factor :math:`L`.
            ///
            /// **2. Krylov Subspace Iterative Solvers**
            /// For very large sparse systems where direct factorization remains too memory-intensive, iterative methods approximate :math:`x` within the :math:`k`-th Krylov subspace:
            /// <math>
            ///     \mathcal{K}_k(A, r_0) = \text{span}\{r_0, A r_0, A^2 r_0, \dots, A^{k-1} r_0\}, \qquad r_0 = b - A x_0
            /// </math>
            /// * **Conjugate Gradient (``ConjGrad``):** Optimal for symmetric positive-definite (SPD) matrices, minimizing the energy norm :math:`\|x - x_k\|_A` at every iteration using short three-term recurrences.
            /// * **Generalized Minimal Residual (``GenMinRes`` / GMRES):** Designed for general non-symmetric sparse matrices, minimizing the Euclidean residual norm :math:`\|b - A x_k\|_2` over :math:`\mathcal{K}_k(A, r_0)`.
            ///
            /// ---
            ///
            /// <header 3> Applied Examples </header>
            ///
            /// <example 1> Fill-In Reduction in Sparse Cholesky via Symrcm and Symamd
            /// Compare the sparsity structure and fill-in of the Cholesky factor :math:`L` on the 60-node Buckminsterfullerene graph (``Bucky()``) shifted to be positive definite, using natural ordering, Reverse Cuthill-McKee (``Symrcm``), and Approximate Minimum Degree (``Symamd``):
            ///
            /// <code>
            {
                SparseMatrix B = Bucky(), R, M;
                B = B + 4 * Speye(60);

                // Compute fill-reducing permutations
                int[] r = Symrcm(B), m = Symamd(B);
                R = B[r, r];
                M = B[m, m];

                // 1. Natural ordering Cholesky factorization
                B.MakeChol();
                Subplot(3, 3, 0);
                Spy(B, 1e-15);
                Title("B-structure");
                Subplot(3, 3, 1);
                Spy(B.L_chol, 1e-15);
                Title("B-chol-structure");
                Subplot(3, 3, 2);
                Spy(B.L_chol * B.L_chol.T, 1e-15);
                Title("Reconstructed-B-structure");

                // 2. Reverse Cuthill-McKee (bandwidth reduction)
                R.MakeChol();
                Subplot(3, 3, 3);
                Spy(R, 1e-15);
                Title("R-structure");
                Subplot(3, 3, 4);
                Spy(R.L_chol, 1e-15);
                Title("R-chol-structure");
                Subplot(3, 3, 5);
                Spy(R.L_chol * R.L_chol.T, 1e-15);
                Title("Reconstructed-R-chol-structure");

                // 3. Approximate Minimum Degree (minimum fill-in)
                M.MakeChol();
                Subplot(3, 3, 6);
                Spy(M, 1e-15);
                Title("M-structure");
                Subplot(3, 3, 7);
                Spy(M.L_chol, 1e-15);
                Title("M-chol-structure");
                Subplot(3, 3, 8);
                Spy(M.L_chol * M.L_chol.T, 1e-15);
                Title("Reconstructed-M-chol-structure");

                SaveAs("Fill_in_Reducing_ReOrdering.png", 1000, 1000);
            }
            /// </code>
            ///
            /// Inspecting the ``Spy`` plots confirms that ``Symrcm`` concentrates nonzeros into a narrow band along the diagonal, while ``Symamd`` minimizes the total nonzero count in ``L_chol``.
            /// </example>
            ///
            /// <example 2> Sparse LU Factorization and Partial Pivoting Structure
            /// Compute the sparse LU decomposition of the Buckminsterfullerene adjacency matrix using ``MakeLU()`` and inspect the row permutation ``pi`` alongside the lower and upper triangular factors ``L_lu`` and ``U_lu``:
            ///
            /// <code>
            {
                SparseMatrix B = Bucky(), L, U;
                Spy(B, 1e-15);

                // Factor B with partial pivoting
                B.MakeLU();
                L = B.L_lu;
                U = B.U_lu;

                Subplot(3, 2, 0);
                Spy(B, 1e-15);
                Title("Bucky-structure");
                Subplot(3, 2, 1);
                Spy(L, 1e-15);
                Title("Lower-Factor-LU-structure");
                Subplot(3, 2, 2);
                Spy(U, 1e-15);
                Title("Upper-Factor-LU-structure");


                var pT = B.pi.T;
                Subplot(3, 2, 3);
                Spy(L[pT, ..], 1e-15);
                Title("Permuted-Lower-Factor-LU-structure");
                Subplot(3, 2, 4);
                Spy(pT * L * U, 1e-15);
                Title("Reconstructed-Bucky-pi*L*U-structure");
                Subplot(3, 2, 5);
                Spy(L[pT, ..] * U, 1e-15);
                Title("Reconstructed-Bucky-L[pi]*U-structure");

                SaveAs("LU_Factorization_and_Pivot.png", 900, 600);

            }
            /// </code>
            /// </example>
            ///
            /// <example 3> Solving a Large SPD Sparse System with Conjugate Gradient (ConjGrad)
            /// Assemble a :math:`20\,001 \times 20\,001` symmetric positive-definite tridiagonal sparse matrix in coordinate (COO) format and solve :math:`A x = b` iteratively using ``ConjGrad``:
            ///
            /// <code>
            {
                int N = 20001;
                double tol = 1e-6, v = N / 2;
                ColVec b = Ones(N);
                int maxiter = 10000;

                List<double> V = [];
                List<int> I = [], J = [];
                for (int i = 0; i < N;)
                {
                    V.Add(Abs(v--)); I.Add(i); J.Add(i);
                    if (i > 0) { V.Add(1); I.Add(i); J.Add(i - 1); }
                    if (++i < N) { V.Add(1); I.Add(i - 1); J.Add(i); }
                }
                SparseMatrix A = new(I, J, V, N, N);

                tic();
                var OutputConjGrad = ConjGrad(A, b, tol, maxiter);
                var t2 = toc();
                Console.WriteLine($"GenMinRes solved to a " +
                    $"relative residual ||Ax-b||/||b|| = {OutputConjGrad.relres:E4} in {t2:F4} sec");
            }
            /// </code>
            /// </example>
            ///
            /// <example 4> Solving a Large Sparse System with GMRES (GenMinRes)
            /// Solve the same :math:`20\,001 \times 20\,001` sparse linear system using the Generalized Minimal Residual method (``GenMinRes``), which generalizes Krylov subspace projection to non-symmetric sparse operators:
            ///
            /// <code>
            {
                int N = 20001;
                double tol = 1e-6, v = N / 2;
                ColVec b = Ones(N);
                int maxiter = 10000;

                List<double> V = [];
                List<int> I = [], J = [];
                for (int i = 0; i < N;)
                {
                    V.Add(Abs(v--)); I.Add(i); J.Add(i);
                    if (i > 0) { V.Add(1); I.Add(i); J.Add(i - 1); }
                    if (++i < N) { V.Add(1); I.Add(i - 1); J.Add(i); }
                }
                SparseMatrix A = new(I, J, V, N, N);

                tic();
                var OutputGMRES = GenMinRes(A, b, tol, maxiter);
                var t2 = toc();

                Console.WriteLine($"GenMinRes solved to a " +
                    $"relative residual ||Ax-b||/||b|| = {OutputGMRES.relres:E4} in {t2:F4} sec");
            }
            /// </code>
            /// </example>
            ///
            /// <example 5> Solving a Large SPD Sparse System with LU factorization compared with preconditioned iterative solver
            /// Assemble a :math:`20\,001 \times 20\,001` symmetric positive-definite tridiagonal sparse matrix in coordinate (COO) format and solve :math:`A x = b` iteratively using ``ConjGrad``:
            ///
            /// <code>
            {
                int N = 20001;
                double tol = 1e-6, v = N / 2;
                ColVec b = Ones(N);
                int maxiter = 10000;

                List<double> V = [];
                List<int> I = [], J = [];
                for (int i = 0; i < N;)
                {
                    V.Add(Abs(v--)); I.Add(i); J.Add(i);
                    if (i > 0) { V.Add(1); I.Add(i); J.Add(i - 1); }
                    if (++i < N) { V.Add(1); I.Add(i - 1); J.Add(i); }
                }
                SparseMatrix A = new(I, J, V, N, N);

                tic();
                var OutputLU = Mldivide(A, b);
                var t1 = toc();

                Console.WriteLine($"Mldivide solved in {t1:F4} sec");
                SparseMatrix M1 = Spdiag(Spdiag(A) + 1);
                tic();
                var OutputGMRES = GenMinRes(A, b, tol, maxiter, M1);
                var t2 = toc();
                Console.WriteLine($"PreConditioned GenMinRes solved to a " +
                    $"relative residual ||Ax-b||/||b|| = {OutputGMRES.relres:E4} in {t2:F4} sec");
            }
            /// </code>
            /// </example>
            /// </BookContent>
        }
    }
}
