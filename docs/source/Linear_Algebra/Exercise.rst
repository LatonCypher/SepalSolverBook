
Exercises: Linear Algebra
=========================

These exercises test your mastery of dense and sparse vectors and matrices,
slicing and logical indexing, broadcasting, matrix factorizations (LU,
Cholesky, generalized Cholesky, SVD, Eigen decomposition) with rank-1 updates,
linear system solvers, and sparse matrix reordering covered in Chapter 6.

Exercise 1: Matrix Construction, Concatenation, and Triangular Extraction (Guided)
----------------------------------------------------------------------------------

Practice constructing structured matrices in SepalSolver using factory
routines, horizontal and vertical concatenation, flipping, and triangular
extraction.


.. code-block:: csharp

   // Step 1: Create a 3x3 identity matrix 'I3', a 3x2 matrix of ones 'O32',
   //         and a 2x5 matrix of zeros 'Z25'.

   // Step 2: Horizontally concatenate I3 and O32 to form a 3x5 block [I3, O32],
   //         then vertically concatenate Z25 below it to produce a 5x5 matrix M.

   // Step 3: Flip M left-to-right and up-to-down, then extract its upper and lower
   //         triangular parts using Triu and Tril.

   // Step 4: Verify that Triu(M) + Tril(M, -1) reconstructs M identically.


Exercise 2: Matrix Slicing and Block Replacement
------------------------------------------------

Construct an :math:`8 \times 8` matrix :math:`A` where entry :math:`A_{ij} = 10i + j`
(using 0-based indexing). Extract the :math:`4 \times 4` central submatrix spanning
rows 2 through 5 and columns 2 through 5, compute its determinant, and overwrite
that :math:`4 \times 4` block inside :math:`A` with ``4.0 * Eye(4)``. Print the
modified matrix :math:`A` to confirm that outer boundary entries remain untouched.

Exercise 3: Recursive Strassen Matrix Multiplication via Slicing (Guided)
-------------------------------------------------------------------------

Implement one level of Strassen's block matrix multiplication algorithm for
two :math:`2n \times 2n` matrices :math:`A` and :math:`B` by partitioning
each matrix into four :math:`n \times n` quadrants using matrix slicing:


.. math::

   \begin{bmatrix} C_{11} & C_{12} \\ C_{21} & C_{22} \end{bmatrix} =
   \begin{bmatrix} A_{11} & A_{12} \\ A_{21} & A_{22} \end{bmatrix}
   \begin{bmatrix} B_{11} & B_{12} \\ B_{21} & B_{22} \end{bmatrix}



.. code-block:: csharp

   // Step 1: Generate two 64x64 random matrices A and B.

   // Step 2: Slice A and B into four 32x32 sub-blocks (A11, A12, A21, A22 and B11, B12, B21, B22).

   // Step 3: Compute Strassen's seven intermediate 32x32 products M1 through M7
   //         (e.g., M1 = (A11 + A22) * (B11 + B22), etc.).

   // Step 4: Assemble C11, C12, C21, C22 from M1..M7, combine them into C_strassen,
   //         and verify that max(|C_strassen - A * B|) < 1e-12.


Exercise 4: Logical Indexing for Thresholding and Outlier Filtering
-------------------------------------------------------------------

Generate a :math:`10 \times 10` matrix :math:`R` drawn from a standard normal
distribution. Use logical indexing with compound boolean conditions to:
1. Count how many entries satisfy :math:`|R_{ij}| > 1.5`.
2. Clamp all entries greater than :math:`2.0` to :math:`2.0` and all entries
less than :math:`-2.0` to :math:`-2.0`.
3. Replace all entries in the band :math:`-0.25 < R_{ij} < 0.25` with exact zeros.

Exercise 5: Row/Column Broadcasting and Outer Products (Guided)
---------------------------------------------------------------

Exploit SepalSolver's distinction between ``ColVec`` (:math:`m \times 1`) and
``RowVec`` (:math:`1 \times n`) to perform rank-1 outer products and matrix
row/column scaling without writing explicit loops.


.. code-block:: csharp

   // Step 1: Define ColVec u = [1.0, 2.0, 3.0, 4.0] and RowVec v = [10.0, 20.0, 30.0].

   // Step 2: Compute the 4x3 outer product M = u * v and verify that M[i, j] == u[i] * v[j].

   // Step 3: Subtract the column-wise mean from each column of M using broadcasting,
   //         and verify that every column of the centered matrix sums to zero.


Exercise 6: RREF, Matrix Rank, and Null Space Basis Verification
----------------------------------------------------------------

Consider the rank-deficient :math:`4 \times 5` matrix:


.. math::

   A = \begin{bmatrix}
   1 & 2 & 3 & 4 & 5 \\
   2 & 4 & 7 & 10 & 13 \\
   3 & 6 & 10 & 14 & 18 \\
   1 & 2 & 4 & 6 & 8
   \end{bmatrix}


Compute the Reduced Row Echelon Form (``Rref``) and an orthonormal basis
:math:`Z` for the null space of :math:`A`. Verify that :math:`\text{rank}(A) + \text{nullity}(A) = 5`
and confirm that :math:`\|A Z\|_\infty < 10^{-13}`.

Exercise 7: LU Factorization and Rank-1 Update Benchmarking (Guided)
--------------------------------------------------------------------

Compare the cost and accuracy of updating an existing LU factorization via
``LU_Rank1Update`` versus re-factorizing from scratch when a matrix undergoes
a rank-1 perturbation :math:`\tilde{A} = A + uv^T`.


.. code-block:: csharp

   // Step 1: Create a 200x200 diagonally dominant Matrix A and call A.MakeLU().

   // Step 2: Construct ColVec u (200x1) and RowVec v (1x200) and form UV = u * v.

   // Step 3: Clone A into A_fresh = A + UV and time A_fresh.MakeLU() using Stopwatch.

   // Step 4: Time A.LU_Rank1Update(UV) on the pre-factored matrix, then verify that
   //         solving (A + UV) * x = b with both factorizations yields identical x
   //         to within 1e-11.


Exercise 8: Condition Number Amplification in Ill-Conditioned Systems
---------------------------------------------------------------------

Construct Hilbert matrices :math:`H_n` of dimensions :math:`n = 4, 8, 12`
where :math:`H_{ij} = \frac{1}{i + j + 1}`. Set the true solution
:math:`x_{\text{true}} = \mathbf{1}_n` and compute :math:`b = H_n x_{\text{true}}`.
Solve :math:`H_n \hat{x} = b` using ``Mldivide``, record the condition number
:math:`\kappa_2(H_n)`, and verify the theoretical error bound
:math:`\frac{\|\hat{x} - x_{\text{true}}\|_2}{\|x_{\text{true}}\|_2} \lesssim \kappa_2(H_n)\,\epsilon_{\text{mach}}`.

Exercise 9: Overdetermined Linear Least Squares (Guided)
--------------------------------------------------------

Fit a 4-parameter model :math:`y(t) = c_0 + c_1 t + c_2 \sin(2\pi t) + c_3 \cos(2\pi t)`
to :math:`m = 100` noisy observations by solving the overdetermined system
:math:`Ac \approx y` (:math:`100 \times 4`) via ``Mldivide`` and normal equations.


.. code-block:: csharp

   // Step 1: Build a 100-element time vector 't' on [0, 2] and generate noisy measurements
   //         y using true parameters c = [2.5, -0.8, 1.2, 0.5].

   // Step 2: Assemble the 100x4 design matrix A = Hcat(ones, t, sin(2*pi*t), cos(2*pi*t)).

   // Step 3: Solve c_qr = A.Mldivide(y) and verify that the residual vector
   //         r = y - A * c_qr is orthogonal to every column of A (||A^T * r|| < 1e-12).


Exercise 10: Iterative Refinement and Conjugate Gradient on SPD Systems
-----------------------------------------------------------------------

Construct a :math:`100 \times 100` symmetric positive-definite (SPD) matrix
:math:`A` with eigenvalues distributed between :math:`1` and :math:`1000`.
Solve :math:`Ax = b` using an iterative solver (such as Conjugate Gradient)
with tolerance :math:`10^{-10}`, plot the relative residual norm
:math:`\|Ax_k - b\|_2 / \|b\|_2` versus iteration count :math:`k`, and compare
the final solution against a direct solve.

Exercise 11: Cholesky Factorization and Positive-Definiteness Testing (Guided)
------------------------------------------------------------------------------

A symmetric matrix :math:`A` is positive definite if and only if it admits
a unique Cholesky factorization :math:`A = R^T R` (or :math:`LL^T`) with
strictly positive diagonal entries.


.. code-block:: csharp

   // Step 1: Generate a random 5x5 matrix B and form a symmetric matrix A = B^T * B + 0.1 * Eye(5).

   // Step 2: Compute the Cholesky factor of A and verify that ||R^T * R - A||_F < 1e-13.

   // Step 3: Perturb A by subtracting a large multiple of Eye(5) so it becomes indefinite,
   //         then test Cholesky factorization (or rank-1 downdate) to observe how
   //         loss of positive definiteness is detected.


Exercise 12: Generalized Cholesky Factorization on Semidefinite / Indefinite Matrices
-------------------------------------------------------------------------------------

In Newton-type optimization, Hessian matrices frequently become singular or
slightly indefinite far from a local minimum. Construct a symmetric indefinite
:math:`6 \times 6` matrix :math:`H` with eigenvalues :math:`\{-2.0, -0.1, 0.0, 1.5, 4.0, 8.0\}`.
Apply SepalSolver's **Generalized Cholesky Factorization** :math:`H + E = LDL^T`
to obtain a positive-definite modified factorization with minimal diagonal
perturbation :math:`E`, and verify that all diagonal entries of :math:`D` are
strictly positive.

Exercise 13: Low-Rank Image / Matrix Compression via SVD (Guided)
-----------------------------------------------------------------

Use Singular Value Decomposition :math:`A = U \Sigma V^T` to construct optimal
rank-:math:`k` approximations :math:`A_k = \sum_{i=1}^k \sigma_i u_i v_i^T`
and verify the Eckart-Young-Mirsky theorem:


.. math::

   \|A - A_k\|_2 = \sigma_{k+1}, \qquad \|A - A_k\|_F = \sqrt{\sum_{i=k+1}^r \sigma_i^2}



.. code-block:: csharp

   // Step 1: Construct a 40x30 smooth test matrix A where A[i, j] = sin(0.2 * i) * cos(0.15 * j)
   //         + 0.3 * exp(-0.05 * (i - j)^2).

   // Step 2: Compute the SVD of A to obtain U, singular values S, and V.

   // Step 3: Reconstruct rank-k approximations A_k for k = 1, 3, 5, 10 using slicing
   //         on U, S, and V.

   // Step 4: Verify that the Frobenius approximation error ||A - A_k||_F matches
   //         sqrt(sum_{i=k+1}^r S[i]^2) to within 1e-13.


Exercise 14: Pseudoinverse and Minimum-Norm Underdetermined Solutions
---------------------------------------------------------------------

Consider an underdetermined :math:`3 \times 6` linear system :math:`Ax = b`
having infinitely many solutions. Using the SVD of :math:`A`, compute the
Moore-Penrose pseudoinverse :math:`A^+ = V \Sigma^+ U^T` and the minimum-norm
solution :math:`x^* = A^+ b`. Generate three other valid solutions
:math:`x_{\text{other}} = x^* + z` (where :math:`z \in \text{null}(A)`) and
verify that :math:`\|x^*\|_2 < \|x_{\text{other}}\|_2` in every case.

Exercise 15: Principal Axes of Inertia via Eigen Decomposition (Guided)
-----------------------------------------------------------------------

Diagonalize a symmetric :math:`3 \times 3` inertia tensor :math:`J` using
Eigen decomposition :math:`J V = V \Lambda` to determine the principal moments
of inertia and orthogonal principal axes of a rigid body.


.. math::

   J = \begin{bmatrix}
   12.0 & -3.0 & 1.5 \\
   -3.0 & 15.0 & -2.0 \\
   1.5 & -2.0 & 10.0
   \end{bmatrix}



.. code-block:: csharp

   // Step 1: Initialize the 3x3 symmetric Matrix J.

   // Step 2: Compute its eigenvalues D and eigenvector matrix V using SepalSolver's
   //         eigen decomposition routine.

   // Step 3: Verify that the eigenvectors are orthonormal (||V^T * V - Eye(3)|| < 1e-13)
   //         and check the decomposition residual ||J * V - V * D|| < 1e-13.


Exercise 16: Power Iteration vs. Built-In Eigen Solver
------------------------------------------------------

Implement the Power Iteration algorithm to compute the dominant eigenvalue
:math:`\lambda_1` and corresponding eigenvector :math:`v_1` of a :math:`15 \times 15`
matrix with strictly separated eigenvalues. Stop when the Rayleigh quotient
changes by less than :math:`10^{-12}`, compare :math:`\lambda_1` against
SepalSolver's built-in eigen decomposition, and verify the theoretical
linear convergence rate governed by :math:`|\lambda_2 / \lambda_1|`.

Exercise 17: Sparse Matrix Assembly, Sparsity Visualization, and Arithmetic (Guided)
------------------------------------------------------------------------------------

Build a large sparse 1D discrete Laplacian matrix of size :math:`N = 1000`
without allocating a dense :math:`1000 \times 1000` array, inspect its nonzero
density, and visualize its banded structure.


.. code-block:: csharp

   // Step 1: Assemble a 1000x1000 tridiagonal SparseMatrix L with 2.0 on the main
   //         diagonal and -1.0 on the first sub- and super-diagonals.

   // Step 2: Query the number of nonzero entries (nnz) and verify that the sparsity
   //         fraction nnz / (N * N) is less than 0.3%.

   // Step 3: Visualize the sparsity pattern of a 50x50 version of L using PlotLib's
   //         spy plot, and verify sparse matrix-vector multiplication L * ones(1000, 1).


Exercise 18: Sparse Slicing and Dynamic Dense-Sparse Interoperability
---------------------------------------------------------------------

Construct a :math:`500 \times 500` ``SparseMatrix`` representing a 5-point
2D finite-difference grid (:math:`25 \times 20` interior nodes). Extract a
:math:`20 \times 20` diagonal block via sparse matrix slicing, convert that
small block to a dense ``Matrix`` to compute its exact eigenvalues, and verify
that memory usage of the full :math:`500 \times 500` sparse object remains
proportional to :math:`\mathcal{O}(N)` rather than :math:`\mathcal{O}(N^2)`.

Exercise 19: Fill-In Reduction via Reordering in Sparse LU/Cholesky (Guided)
----------------------------------------------------------------------------

When factoring sparse matrices from 2D meshes or networks, naive elimination
creates severe nonzero fill-in. Compare incomplete and complete sparse
factorizations with and without fill-reducing column/symmetric reordering.


.. code-block:: csharp

   // Step 1: Construct an arrow-head SparseMatrix A of size 400x400 where row 0 and
   //         column 0 are completely dense, and the remaining diagonal is nonzero.

   // Step 2: Factor A without reordering and record the nonzero count of the resulting
   //         L and U factors (observing near-complete fill-in).

   // Step 3: Apply fill-reducing reordering (such as AMD / Reverse Cuthill-McKee)
   //         before factoring, and compare both factor nonzeros and solve time.


Exercise 20: Solving a 2D Poisson Sparse Linear System
------------------------------------------------------

Discretize the 2D steady-state heat conduction equation :math:`-\nabla^2 T = f(x, y)`
on the unit square :math:`(x, y) \in [0, 1]^2` with homogeneous Dirichlet
boundary conditions :math:`T = 0` on all four edges, using an interior grid
of :math:`60 \times 60` unknowns (:math:`N = 3600` equations) and source term
:math:`f(x, y) = 2\pi^2 \sin(\pi x)\sin(\pi y)`.

Your workflow must:
1. Assemble the :math:`3600 \times 3600` 5-point Laplacian ``SparseMatrix`` :math:`A`
and right-hand-side vector :math:`b`.
2. Solve :math:`AT = b` using SepalSolver's sparse linear solver.
3. Compare the numerical solution against the exact analytical solution
:math:`T_{\text{exact}}(x, y) = \sin(\pi x)\sin(\pi y)` and report the
maximum nodal error and solver runtime.
Exercise 21: Fill-In Reduction Comparison on the Bucky Graph (Guided)
---------------------------------------------------------------------

Quantify how symmetric graph reorderings reduce nonzero fill-in during
sparse Cholesky factorization :math:`A = L L^T` on the shifted
Buckminsterfullerene adjacency matrix :math:`B = \text{Bucky}() + 4 I_{60}`.


.. code-block:: csharp

   // Step 1: Construct B = Bucky() + 4 * Speye(60) and compute the Reverse Cuthill-McKee
   //         permutation r = Symrcm(B) and Approximate Minimum Degree permutation p = Symamd(B).

   // Step 2: Form permuted sparse matrices R = B[r, r] and S = B[p, p], then call
   //         MakeChol() on B, R, and S.

   // Step 3: Compare the nonzero counts (nnz) of B.L_chol, R.L_chol, and S.L_chol,
   //         and visualize the fill-in patterns using Spy(L, 1e-15).

   // Step 4: Verify that S.L_chol * S.L_chol.T reconstructs S to within 1e-14.


Exercise 22: Sparse LU Factorization and Partial Pivoting Verification
----------------------------------------------------------------------

Factor the unshifted Buckminsterfullerene matrix :math:`B = \text{Bucky}()` using
``B.MakeLU()``. Extract the lower triangular factor ``L = B.L_lu``, upper
triangular factor ``U = B.U_lu``, and pivot permutation ``pi = B.pi``.
Verify the pivoted decomposition identity :math:`\|P B - L U\|_F < 10^{-14}`,
solve :math:`B x = \mathbf{1}_{60}` using the sparse factors, and inspect the
sparsity patterns of ``L`` and ``U`` with ``Spy``.

Exercise 23: Scaling of Conjugate Gradient (ConjGrad) on Large SPD Systems (Guided)
-----------------------------------------------------------------------------------

Solve a large symmetric positive-definite tridiagonal system :math:`A x = b` of
size :math:`N = 25\,000` assembled in coordinate (COO) format using SepalSolver's
Conjugate Gradient solver (``ConjGrad``), and examine how condition number
affects iteration count.


.. code-block:: csharp

   // Step 1: Assemble an N x N (N = 25000) SPD tridiagonal SparseMatrix A in COO format
   //         with main diagonal entries d_i = 4.0 (well-conditioned) and off-diagonal
   //         entries -1.0, and right-hand side b = Ones(N).

   // Step 2: Time ConjGrad(A, b, 1e-8, 2000) using tic() and toc(), and compute the
   //         relative residual norm ||A * x - b||_2 / ||b||_2.

   // Step 3: Repeat the experiment with main diagonal entries d_i = 2.001 (ill-conditioned
   //         discrete 1D Laplacian with large condition number) and compare the iteration
   //         count and runtime against the well-conditioned case.


Exercise 24: Solving Non-Symmetric Advection-Diffusion Systems with GenMinRes
-----------------------------------------------------------------------------

Discretize the 1D steady-state advection-diffusion equation
:math:`-\nu u''(x) + c u'(x) = 1` on :math:`x \in [0, 1]` with
:math:`u(0) = u(1) = 0`, diffusivity :math:`\nu = 0.01`, and advection speed
:math:`c = 2.0` on an interior grid of :math:`N = 2000` nodes using upwind
finite differences, yielding a non-symmetric tridiagonal ``SparseMatrix`` :math:`A`.

Your workflow must:
1. Assemble the non-symmetric :math:`2000 \times 2000` ``SparseMatrix`` :math:`A`
and verify that :math:`\|A - A^T\|_F > 0` (confirming why ``ConjGrad`` is
inapplicable).
2. Solve :math:`A u = b` using ``GenMinRes(A, b, 1e-8, 2000)`` timed with
``tic()`` and ``toc()``.
3. Compare the iterative solution against a direct sparse solve and plot the
boundary-layer profile :math:`u(x)` near :math:`x = 1`.

Exercises: Linear Algebra
=========================

These exercises test your mastery of dense and sparse vectors and matrices,
slicing and logical indexing, broadcasting, matrix factorizations (LU,
Cholesky, generalized Cholesky, SVD, Eigen decomposition) with rank-1 updates,
linear system solvers, and sparse matrix reordering covered in Chapter 6.

Exercise 1: Matrix Construction, Concatenation, and Triangular Extraction (Guided)
----------------------------------------------------------------------------------

Practice constructing structured matrices in SepalSolver using factory
routines, horizontal and vertical concatenation, flipping, and triangular
extraction.


.. code-block:: csharp

   // Step 1: Create a 3x3 identity matrix 'I3', a 3x2 matrix of ones 'O32',
   //         and a 2x5 matrix of zeros 'Z25'.

   // Step 2: Horizontally concatenate I3 and O32 to form a 3x5 block [I3, O32],
   //         then vertically concatenate Z25 below it to produce a 5x5 matrix M.

   // Step 3: Flip M left-to-right and up-to-down, then extract its upper and lower
   //         triangular parts using Triu and Tril.

   // Step 4: Verify that Triu(M) + Tril(M, -1) reconstructs M identically.


Exercise 2: Matrix Slicing and Block Replacement
------------------------------------------------

Construct an :math:`8 \times 8` matrix :math:`A` where entry :math:`A_{ij} = 10i + j`
(using 0-based indexing). Extract the :math:`4 \times 4` central submatrix spanning
rows 2 through 5 and columns 2 through 5, compute its determinant, and overwrite
that :math:`4 \times 4` block inside :math:`A` with ``4.0 * Eye(4)``. Print the
modified matrix :math:`A` to confirm that outer boundary entries remain untouched.

Exercise 3: Recursive Strassen Matrix Multiplication via Slicing (Guided)
-------------------------------------------------------------------------

Implement one level of Strassen's block matrix multiplication algorithm for
two :math:`2n \times 2n` matrices :math:`A` and :math:`B` by partitioning
each matrix into four :math:`n \times n` quadrants using matrix slicing:


.. math::

   \begin{bmatrix} C_{11} & C_{12} \\ C_{21} & C_{22} \end{bmatrix} =
   \begin{bmatrix} A_{11} & A_{12} \\ A_{21} & A_{22} \end{bmatrix}
   \begin{bmatrix} B_{11} & B_{12} \\ B_{21} & B_{22} \end{bmatrix}



.. code-block:: csharp

   // Step 1: Generate two 64x64 random matrices A and B.

   // Step 2: Slice A and B into four 32x32 sub-blocks (A11, A12, A21, A22 and B11, B12, B21, B22).

   // Step 3: Compute Strassen's seven intermediate 32x32 products M1 through M7
   //         (e.g., M1 = (A11 + A22) * (B11 + B22), etc.).

   // Step 4: Assemble C11, C12, C21, C22 from M1..M7, combine them into C_strassen,
   //         and verify that max(|C_strassen - A * B|) < 1e-12.


Exercise 4: Logical Indexing for Thresholding and Outlier Filtering
-------------------------------------------------------------------

Generate a :math:`10 \times 10` matrix :math:`R` drawn from a standard normal
distribution. Use logical indexing with compound boolean conditions to:
1. Count how many entries satisfy :math:`|R_{ij}| > 1.5`.
2. Clamp all entries greater than :math:`2.0` to :math:`2.0` and all entries
less than :math:`-2.0` to :math:`-2.0`.
3. Replace all entries in the band :math:`-0.25 < R_{ij} < 0.25` with exact zeros.

Exercise 5: Row/Column Broadcasting and Outer Products (Guided)
---------------------------------------------------------------

Exploit SepalSolver's distinction between ``ColVec`` (:math:`m \times 1`) and
``RowVec`` (:math:`1 \times n`) to perform rank-1 outer products and matrix
row/column scaling without writing explicit loops.


.. code-block:: csharp

   // Step 1: Define ColVec u = [1.0, 2.0, 3.0, 4.0] and RowVec v = [10.0, 20.0, 30.0].

   // Step 2: Compute the 4x3 outer product M = u * v and verify that M[i, j] == u[i] * v[j].

   // Step 3: Subtract the column-wise mean from each column of M using broadcasting,
   //         and verify that every column of the centered matrix sums to zero.


Exercise 6: RREF, Matrix Rank, and Null Space Basis Verification
----------------------------------------------------------------

Consider the rank-deficient :math:`4 \times 5` matrix:


.. math::

   A = \begin{bmatrix}
   1 & 2 & 3 & 4 & 5 \\
   2 & 4 & 7 & 10 & 13 \\
   3 & 6 & 10 & 14 & 18 \\
   1 & 2 & 4 & 6 & 8
   \end{bmatrix}


Compute the Reduced Row Echelon Form (``Rref``) and an orthonormal basis
:math:`Z` for the null space of :math:`A`. Verify that :math:`\text{rank}(A) + \text{nullity}(A) = 5`
and confirm that :math:`\|A Z\|_\infty < 10^{-13}`.

Exercise 7: LU Factorization and Rank-1 Update Benchmarking (Guided)
--------------------------------------------------------------------

Compare the cost and accuracy of updating an existing LU factorization via
``LU_Rank1Update`` versus re-factorizing from scratch when a matrix undergoes
a rank-1 perturbation :math:`\tilde{A} = A + uv^T`.


.. code-block:: csharp

   // Step 1: Create a 200x200 diagonally dominant Matrix A and call A.MakeLU().

   // Step 2: Construct ColVec u (200x1) and RowVec v (1x200) and form UV = u * v.

   // Step 3: Clone A into A_fresh = A + UV and time A_fresh.MakeLU() using Stopwatch.

   // Step 4: Time A.LU_Rank1Update(UV) on the pre-factored matrix, then verify that
   //         solving (A + UV) * x = b with both factorizations yields identical x
   //         to within 1e-11.


Exercise 8: Condition Number Amplification in Ill-Conditioned Systems
---------------------------------------------------------------------

Construct Hilbert matrices :math:`H_n` of dimensions :math:`n = 4, 8, 12`
where :math:`H_{ij} = \frac{1}{i + j + 1}`. Set the true solution
:math:`x_{\text{true}} = \mathbf{1}_n` and compute :math:`b = H_n x_{\text{true}}`.
Solve :math:`H_n \hat{x} = b` using ``Mldivide``, record the condition number
:math:`\kappa_2(H_n)`, and verify the theoretical error bound
:math:`\frac{\|\hat{x} - x_{\text{true}}\|_2}{\|x_{\text{true}}\|_2} \lesssim \kappa_2(H_n)\,\epsilon_{\text{mach}}`.

Exercise 9: Overdetermined Linear Least Squares (Guided)
--------------------------------------------------------

Fit a 4-parameter model :math:`y(t) = c_0 + c_1 t + c_2 \sin(2\pi t) + c_3 \cos(2\pi t)`
to :math:`m = 100` noisy observations by solving the overdetermined system
:math:`Ac \approx y` (:math:`100 \times 4`) via ``Mldivide`` and normal equations.


.. code-block:: csharp

   // Step 1: Build a 100-element time vector 't' on [0, 2] and generate noisy measurements
   //         y using true parameters c = [2.5, -0.8, 1.2, 0.5].

   // Step 2: Assemble the 100x4 design matrix A = Hcat(ones, t, sin(2*pi*t), cos(2*pi*t)).

   // Step 3: Solve c_qr = A.Mldivide(y) and verify that the residual vector
   //         r = y - A * c_qr is orthogonal to every column of A (||A^T * r|| < 1e-12).


Exercise 10: Iterative Refinement and Conjugate Gradient on SPD Systems
-----------------------------------------------------------------------

Construct a :math:`100 \times 100` symmetric positive-definite (SPD) matrix
:math:`A` with eigenvalues distributed between :math:`1` and :math:`1000`.
Solve :math:`Ax = b` using an iterative solver (such as Conjugate Gradient)
with tolerance :math:`10^{-10}`, plot the relative residual norm
:math:`\|Ax_k - b\|_2 / \|b\|_2` versus iteration count :math:`k`, and compare
the final solution against a direct solve.

Exercise 11: Cholesky Factorization and Positive-Definiteness Testing (Guided)
------------------------------------------------------------------------------

A symmetric matrix :math:`A` is positive definite if and only if it admits
a unique Cholesky factorization :math:`A = R^T R` (or :math:`LL^T`) with
strictly positive diagonal entries.


.. code-block:: csharp

   // Step 1: Generate a random 5x5 matrix B and form a symmetric matrix A = B^T * B + 0.1 * Eye(5).

   // Step 2: Compute the Cholesky factor of A and verify that ||R^T * R - A||_F < 1e-13.

   // Step 3: Perturb A by subtracting a large multiple of Eye(5) so it becomes indefinite,
   //         then test Cholesky factorization (or rank-1 downdate) to observe how
   //         loss of positive definiteness is detected.


Exercise 12: Generalized Cholesky Factorization on Semidefinite / Indefinite Matrices
-------------------------------------------------------------------------------------

In Newton-type optimization, Hessian matrices frequently become singular or
slightly indefinite far from a local minimum. Construct a symmetric indefinite
:math:`6 \times 6` matrix :math:`H` with eigenvalues :math:`\{-2.0, -0.1, 0.0, 1.5, 4.0, 8.0\}`.
Apply SepalSolver's **Generalized Cholesky Factorization** :math:`H + E = LDL^T`
to obtain a positive-definite modified factorization with minimal diagonal
perturbation :math:`E`, and verify that all diagonal entries of :math:`D` are
strictly positive.

Exercise 13: Low-Rank Image / Matrix Compression via SVD (Guided)
-----------------------------------------------------------------

Use Singular Value Decomposition :math:`A = U \Sigma V^T` to construct optimal
rank-:math:`k` approximations :math:`A_k = \sum_{i=1}^k \sigma_i u_i v_i^T`
and verify the Eckart-Young-Mirsky theorem:


.. math::

   \|A - A_k\|_2 = \sigma_{k+1}, \qquad \|A - A_k\|_F = \sqrt{\sum_{i=k+1}^r \sigma_i^2}



.. code-block:: csharp

   // Step 1: Construct a 40x30 smooth test matrix A where A[i, j] = sin(0.2 * i) * cos(0.15 * j)
   //         + 0.3 * exp(-0.05 * (i - j)^2).

   // Step 2: Compute the SVD of A to obtain U, singular values S, and V.

   // Step 3: Reconstruct rank-k approximations A_k for k = 1, 3, 5, 10 using slicing
   //         on U, S, and V.

   // Step 4: Verify that the Frobenius approximation error ||A - A_k||_F matches
   //         sqrt(sum_{i=k+1}^r S[i]^2) to within 1e-13.


Exercise 14: Pseudoinverse and Minimum-Norm Underdetermined Solutions
---------------------------------------------------------------------

Consider an underdetermined :math:`3 \times 6` linear system :math:`Ax = b`
having infinitely many solutions. Using the SVD of :math:`A`, compute the
Moore-Penrose pseudoinverse :math:`A^+ = V \Sigma^+ U^T` and the minimum-norm
solution :math:`x^* = A^+ b`. Generate three other valid solutions
:math:`x_{\text{other}} = x^* + z` (where :math:`z \in \text{null}(A)`) and
verify that :math:`\|x^*\|_2 < \|x_{\text{other}}\|_2` in every case.

Exercise 15: Principal Axes of Inertia via Eigen Decomposition (Guided)
-----------------------------------------------------------------------

Diagonalize a symmetric :math:`3 \times 3` inertia tensor :math:`J` using
Eigen decomposition :math:`J V = V \Lambda` to determine the principal moments
of inertia and orthogonal principal axes of a rigid body.


.. math::

   J = \begin{bmatrix}
   12.0 & -3.0 & 1.5 \\
   -3.0 & 15.0 & -2.0 \\
   1.5 & -2.0 & 10.0
   \end{bmatrix}



.. code-block:: csharp

   // Step 1: Initialize the 3x3 symmetric Matrix J.

   // Step 2: Compute its eigenvalues D and eigenvector matrix V using SepalSolver's
   //         eigen decomposition routine.

   // Step 3: Verify that the eigenvectors are orthonormal (||V^T * V - Eye(3)|| < 1e-13)
   //         and check the decomposition residual ||J * V - V * D|| < 1e-13.


Exercise 16: Power Iteration vs. Built-In Eigen Solver
------------------------------------------------------

Implement the Power Iteration algorithm to compute the dominant eigenvalue
:math:`\lambda_1` and corresponding eigenvector :math:`v_1` of a :math:`15 \times 15`
matrix with strictly separated eigenvalues. Stop when the Rayleigh quotient
changes by less than :math:`10^{-12}`, compare :math:`\lambda_1` against
SepalSolver's built-in eigen decomposition, and verify the theoretical
linear convergence rate governed by :math:`|\lambda_2 / \lambda_1|`.

Exercise 17: Sparse Matrix Assembly, Sparsity Visualization, and Arithmetic (Guided)
------------------------------------------------------------------------------------

Build a large sparse 1D discrete Laplacian matrix of size :math:`N = 1000`
without allocating a dense :math:`1000 \times 1000` array, inspect its nonzero
density, and visualize its banded structure.


.. code-block:: csharp

   // Step 1: Assemble a 1000x1000 tridiagonal SparseMatrix L with 2.0 on the main
   //         diagonal and -1.0 on the first sub- and super-diagonals.

   // Step 2: Query the number of nonzero entries (nnz) and verify that the sparsity
   //         fraction nnz / (N * N) is less than 0.3%.

   // Step 3: Visualize the sparsity pattern of a 50x50 version of L using PlotLib's
   //         spy plot, and verify sparse matrix-vector multiplication L * ones(1000, 1).


Exercise 18: Sparse Slicing and Dynamic Dense-Sparse Interoperability
---------------------------------------------------------------------

Construct a :math:`500 \times 500` ``SparseMatrix`` representing a 5-point
2D finite-difference grid (:math:`25 \times 20` interior nodes). Extract a
:math:`20 \times 20` diagonal block via sparse matrix slicing, convert that
small block to a dense ``Matrix`` to compute its exact eigenvalues, and verify
that memory usage of the full :math:`500 \times 500` sparse object remains
proportional to :math:`\mathcal{O}(N)` rather than :math:`\mathcal{O}(N^2)`.

Exercise 19: Fill-In Reduction via Reordering in Sparse LU/Cholesky (Guided)
----------------------------------------------------------------------------

When factoring sparse matrices from 2D meshes or networks, naive elimination
creates severe nonzero fill-in. Compare incomplete and complete sparse
factorizations with and without fill-reducing column/symmetric reordering.


.. code-block:: csharp

   // Step 1: Construct an arrow-head SparseMatrix A of size 400x400 where row 0 and
   //         column 0 are completely dense, and the remaining diagonal is nonzero.

   // Step 2: Factor A without reordering and record the nonzero count of the resulting
   //         L and U factors (observing near-complete fill-in).

   // Step 3: Apply fill-reducing reordering (such as AMD / Reverse Cuthill-McKee)
   //         before factoring, and compare both factor nonzeros and solve time.


Exercise 20: Solving a 2D Poisson Sparse Linear System
------------------------------------------------------

Discretize the 2D steady-state heat conduction equation :math:`-\nabla^2 T = f(x, y)`
on the unit square :math:`(x, y) \in [0, 1]^2` with homogeneous Dirichlet
boundary conditions :math:`T = 0` on all four edges, using an interior grid
of :math:`60 \times 60` unknowns (:math:`N = 3600` equations) and source term
:math:`f(x, y) = 2\pi^2 \sin(\pi x)\sin(\pi y)`.

Your workflow must:
1. Assemble the :math:`3600 \times 3600` 5-point Laplacian ``SparseMatrix`` :math:`A`
and right-hand-side vector :math:`b`.
2. Solve :math:`AT = b` using SepalSolver's sparse linear solver.
3. Compare the numerical solution against the exact analytical solution
:math:`T_{\text{exact}}(x, y) = \sin(\pi x)\sin(\pi y)` and report the
maximum nodal error and solver runtime.
Exercise 21: Fill-In Reduction Comparison on the Bucky Graph (Guided)
---------------------------------------------------------------------

Quantify how symmetric graph reorderings reduce nonzero fill-in during
sparse Cholesky factorization :math:`A = L L^T` on the shifted
Buckminsterfullerene adjacency matrix :math:`B = \text{Bucky}() + 4 I_{60}`.


.. code-block:: csharp

   // Step 1: Construct B = Bucky() + 4 * Speye(60) and compute the Reverse Cuthill-McKee
   //         permutation r = Symrcm(B) and Approximate Minimum Degree permutation p = Symamd(B).

   // Step 2: Form permuted sparse matrices R = B[r, r] and S = B[p, p], then call
   //         MakeChol() on B, R, and S.

   // Step 3: Compare the nonzero counts (nnz) of B.L_chol, R.L_chol, and S.L_chol,
   //         and visualize the fill-in patterns using Spy(L, 1e-15).

   // Step 4: Verify that S.L_chol * S.L_chol.T reconstructs S to within 1e-14.


Exercise 22: Sparse LU Factorization and Partial Pivoting Verification
----------------------------------------------------------------------

Factor the unshifted Buckminsterfullerene matrix :math:`B = \text{Bucky}()` using
``B.MakeLU()``. Extract the lower triangular factor ``L = B.L_lu``, upper
triangular factor ``U = B.U_lu``, and pivot permutation ``pi = B.pi``.
Verify the pivoted decomposition identity :math:`\|P B - L U\|_F < 10^{-14}`,
solve :math:`B x = \mathbf{1}_{60}` using the sparse factors, and inspect the
sparsity patterns of ``L`` and ``U`` with ``Spy``.

Exercise 23: Scaling of Conjugate Gradient (ConjGrad) on Large SPD Systems (Guided)
-----------------------------------------------------------------------------------

Solve a large symmetric positive-definite tridiagonal system :math:`A x = b` of
size :math:`N = 25\,000` assembled in coordinate (COO) format using SepalSolver's
Conjugate Gradient solver (``ConjGrad``), and examine how condition number
affects iteration count.


.. code-block:: csharp

   // Step 1: Assemble an N x N (N = 25000) SPD tridiagonal SparseMatrix A in COO format
   //         with main diagonal entries d_i = 4.0 (well-conditioned) and off-diagonal
   //         entries -1.0, and right-hand side b = Ones(N).

   // Step 2: Time ConjGrad(A, b, 1e-8, 2000) using tic() and toc(), and compute the
   //         relative residual norm ||A * x - b||_2 / ||b||_2.

   // Step 3: Repeat the experiment with main diagonal entries d_i = 2.001 (ill-conditioned
   //         discrete 1D Laplacian with large condition number) and compare the iteration
   //         count and runtime against the well-conditioned case.


Exercise 24: Solving Non-Symmetric Advection-Diffusion Systems with GenMinRes
-----------------------------------------------------------------------------

Discretize the 1D steady-state advection-diffusion equation
:math:`-\nu u''(x) + c u'(x) = 1` on :math:`x \in [0, 1]` with
:math:`u(0) = u(1) = 0`, diffusivity :math:`\nu = 0.01`, and advection speed
:math:`c = 2.0` on an interior grid of :math:`N = 2000` nodes using upwind
finite differences, yielding a non-symmetric tridiagonal ``SparseMatrix`` :math:`A`.

Your workflow must:
1. Assemble the non-symmetric :math:`2000 \times 2000` ``SparseMatrix`` :math:`A`
and verify that :math:`\|A - A^T\|_F > 0` (confirming why ``ConjGrad`` is
inapplicable).
2. Solve :math:`A u = b` using ``GenMinRes(A, b, 1e-8, 2000)`` timed with
``tic()`` and ``toc()``.
3. Compare the iterative solution against a direct sparse solve and plot the
boundary-layer profile :math:`u(x)` near :math:`x = 1`.
