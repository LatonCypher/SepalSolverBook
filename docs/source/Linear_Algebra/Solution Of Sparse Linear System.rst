Solution Of Sparse Linear System
================================


Solution of Sparse Linear Systems
---------------------------------

Solving large sparse linear systems :math:`A x = b` arising from finite-difference discretizations, finite-element meshes, and network graphs requires specialized algorithms that preserve sparsity and avoid :math:`\mathcal{O}(n^3)` dense memory and compute bottlenecks.
SepalSolver provides two complementary solution paradigms: **direct sparse factorizations** paired with fill-reducing graph reorderings, and **Krylov subspace iterative solvers** for large-scale systems.

Mathematical Foundation

**1. Direct Sparse Solvers and Fill-In Reordering**
When factoring a sparse matrix :math:`A` via Cholesky (:math:`A = L L^T`) or LU decomposition (:math:`P A = L U`), zero entries inside the sparsity pattern often become nonzero during Gaussian elimination—a phenomenon called **fill-in**.
Applying a symmetric permutation matrix :math:`P` (or permutation index vector :math:`p`) transforms the system to:

.. math::

   (P A P^T)(P x) = P b


SepalSolver implements two standard graph-theoretic ordering algorithms to minimize bandwidth and fill-in prior to calling ``MakeChol()`` or ``MakeLU()``:
* **Reverse Cuthill-McKee (``Symrcm``):** Reduces the matrix bandwidth, clustering nonzeros tightly around the main diagonal.
* **Symmetric Approximate Minimum Degree (``Symamd``):** Minimizes the total number of nonzeros (fill-in) generated inside the Cholesky factor :math:`L`.

**2. Krylov Subspace Iterative Solvers**
For very large sparse systems where direct factorization remains too memory-intensive, iterative methods approximate :math:`x` within the :math:`k`-th Krylov subspace:

.. math::

   \mathcal{K}_k(A, r_0) = \text{span}\{r_0, A r_0, A^2 r_0, \dots, A^{k-1} r_0\}, \qquad r_0 = b - A x_0

* **Conjugate Gradient (``ConjGrad``):** Optimal for symmetric positive-definite (SPD) matrices, minimizing the energy norm :math:`\|x - x_k\|_A` at every iteration using short three-term recurrences.
* **Generalized Minimal Residual (``GenMinRes`` / GMRES):** Designed for general non-symmetric sparse matrices, minimizing the Euclidean residual norm :math:`\|b - A x_k\|_2` over :math:`\mathcal{K}_k(A, r_0)`.

---

Applied Examples
^^^^^^^^^^^^^^^^


.. admonition:: Example 1 :  Fill-In Reduction in Sparse Cholesky via Symrcm and Symamd

   Compare the sparsity structure and fill-in of the Cholesky factor :math:`L` on the 60-node Buckminsterfullerene graph (``Bucky()``) shifted to be positive definite, using natural ordering, Reverse Cuthill-McKee (``Symrcm``), and Approximate Minimum Degree (``Symamd``):
   
   
   .. code-block:: csharp
   
      SparseMatrix B = Bucky(), R, S;
      B = B + 4 * Speye(60);
   
      // Compute fill-reducing permutations
      int[] r = Symrcm(B), p = Symamd(B);
      R = B[r, r];
      S = B[p, p];
   
      // 1. Natural ordering Cholesky factorization
      B.MakeChol();
      Spy(B, 1e-15);
      Spy(B.L_chol, 1e-15);
      Spy(B.L_chol * B.L_chol.T, 1e-15);
   
      // 2. Reverse Cuthill-McKee (bandwidth reduction)
      R.MakeChol();
      Spy(R, 1e-15);
      Spy(R.L_chol, 1e-15);
      Spy(R.L_chol * R.L_chol.T, 1e-15);
   
      // 3. Approximate Minimum Degree (minimum fill-in)
      S.MakeChol();
      Spy(S, 1e-15);
      Spy(S.L_chol, 1e-15);
      Spy(S.L_chol * S.L_chol.T, 1e-15);
   
   
   Inspecting the ``Spy`` plots confirms that ``Symrcm`` concentrates nonzeros into a narrow band along the diagonal, while ``Symamd`` minimizes the total nonzero count in ``L_chol``.


.. admonition:: Example 2 :  Sparse LU Factorization and Partial Pivoting Structure

   Compute the sparse LU decomposition of the Buckminsterfullerene adjacency matrix using ``MakeLU()`` and inspect the row permutation ``pi`` alongside the lower and upper triangular factors ``L_lu`` and ``U_lu``:
   
   
   .. code-block:: csharp
   
      SparseMatrix B = Bucky(), L, U;
      Spy(B, 1e-15);
   
      // Factor B with partial pivoting
      B.MakeLU();
      L = B.L_lu;
      U = B.U_lu;
   
      var pT = B.pi.T;
      Spy(L[pT, ..], 1e-15);
      Spy(U, 1e-15);
      Spy(pT * L * U, 1e-15);
      Spy(L[pT, ..] * U, 1e-15);
      Spy(L, 1e-15);
      Spy(U, 1e-15);
   


.. admonition:: Example 3 :  Solving a Large SPD Sparse System with Conjugate Gradient (ConjGrad)

   Assemble a :math:`20\,001 \times 20\,001` symmetric positive-definite tridiagonal sparse matrix in coordinate (COO) format and solve :math:`A x = b` iteratively using ``ConjGrad``:
   
   
   .. code-block:: csharp
   
      int N = 2001;
      double tol = 1e-6, v = N / 2;
      ColVec b = Ones(N);
      int maxiter = 1000;
   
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
      var Output = ConjGrad(A, b, tol, maxiter);
      var t2 = toc();
   
      Console.WriteLine($"ConjGrad converged in {t2:F4} sec");
   
   
   

Ouput

   
   .. terminal::
   
      ConjGrad converged in 0.1171 sec


.. admonition:: Example 4 :  Solving a Large Sparse System with GMRES (GenMinRes)

   Solve the same :math:`20\,001 \times 20\,001` sparse linear system using the Generalized Minimal Residual method (``GenMinRes``), which generalizes Krylov subspace projection to non-symmetric sparse operators:
   
   
   .. code-block:: csharp
   
      int N = 2001;
      double tol = 1e-6, v = N / 2;
      ColVec b = Ones(N);
      int maxiter = 1000;
   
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
      var Output = GenMinRes(A, b, tol, maxiter);
      var t2 = toc();
   
      Console.WriteLine($"GenMinRes converged in {t2:F4} sec");
   
   
   

Ouput

   
   .. terminal::
   
      GenMinRes converged in 8.6320 sec


Solution of Sparse Linear Systems
---------------------------------

Solving large sparse linear systems :math:`A x = b` arising from finite-difference discretizations, finite-element meshes, and network graphs requires specialized algorithms that preserve sparsity and avoid :math:`\mathcal{O}(n^3)` dense memory and compute bottlenecks.
SepalSolver provides two complementary solution paradigms: **direct sparse factorizations** paired with fill-reducing graph reorderings, and **Krylov subspace iterative solvers** for large-scale systems.

Mathematical Foundation

**1. Direct Sparse Solvers and Fill-In Reordering**
When factoring a sparse matrix :math:`A` via Cholesky (:math:`A = L L^T`) or LU decomposition (:math:`P A = L U`), zero entries inside the sparsity pattern often become nonzero during Gaussian elimination—a phenomenon called **fill-in**.
Applying a symmetric permutation matrix :math:`P` (or permutation index vector :math:`p`) transforms the system to:

.. math::

   (P A P^T)(P x) = P b


SepalSolver implements two standard graph-theoretic ordering algorithms to minimize bandwidth and fill-in prior to calling ``MakeChol()`` or ``MakeLU()``:
* **Reverse Cuthill-McKee (``Symrcm``):** Reduces the matrix bandwidth, clustering nonzeros tightly around the main diagonal.
* **Symmetric Approximate Minimum Degree (``Symamd``):** Minimizes the total number of nonzeros (fill-in) generated inside the Cholesky factor :math:`L`.

**2. Krylov Subspace Iterative Solvers**
For very large sparse systems where direct factorization remains too memory-intensive, iterative methods approximate :math:`x` within the :math:`k`-th Krylov subspace:

.. math::

   \mathcal{K}_k(A, r_0) = \text{span}\{r_0, A r_0, A^2 r_0, \dots, A^{k-1} r_0\}, \qquad r_0 = b - A x_0

* **Conjugate Gradient (``ConjGrad``):** Optimal for symmetric positive-definite (SPD) matrices, minimizing the energy norm :math:`\|x - x_k\|_A` at every iteration using short three-term recurrences.
* **Generalized Minimal Residual (``GenMinRes`` / GMRES):** Designed for general non-symmetric sparse matrices, minimizing the Euclidean residual norm :math:`\|b - A x_k\|_2` over :math:`\mathcal{K}_k(A, r_0)`.

---

Applied Examples
^^^^^^^^^^^^^^^^


.. admonition:: Example 1 :  Fill-In Reduction in Sparse Cholesky via Symrcm and Symamd

   Compare the sparsity structure and fill-in of the Cholesky factor :math:`L` on the 60-node Buckminsterfullerene graph (``Bucky()``) shifted to be positive definite, using natural ordering, Reverse Cuthill-McKee (``Symrcm``), and Approximate Minimum Degree (``Symamd``):
   
   
   .. code-block:: csharp
   
      SparseMatrix B = Bucky(), R, S;
      B = B + 4 * Speye(60);
   
      // Compute fill-reducing permutations
      int[] r = Symrcm(B), p = Symamd(B);
      R = B[r, r];
      S = B[p, p];
   
      // 1. Natural ordering Cholesky factorization
      B.MakeChol();
      Spy(B, 1e-15);
      Spy(B.L_chol, 1e-15);
      Spy(B.L_chol * B.L_chol.T, 1e-15);
   
      // 2. Reverse Cuthill-McKee (bandwidth reduction)
      R.MakeChol();
      Spy(R, 1e-15);
      Spy(R.L_chol, 1e-15);
      Spy(R.L_chol * R.L_chol.T, 1e-15);
   
      // 3. Approximate Minimum Degree (minimum fill-in)
      S.MakeChol();
      Spy(S, 1e-15);
      Spy(S.L_chol, 1e-15);
      Spy(S.L_chol * S.L_chol.T, 1e-15);
   
   
   Inspecting the ``Spy`` plots confirms that ``Symrcm`` concentrates nonzeros into a narrow band along the diagonal, while ``Symamd`` minimizes the total nonzero count in ``L_chol``.


.. admonition:: Example 2 :  Sparse LU Factorization and Partial Pivoting Structure

   Compute the sparse LU decomposition of the Buckminsterfullerene adjacency matrix using ``MakeLU()`` and inspect the row permutation ``pi`` alongside the lower and upper triangular factors ``L_lu`` and ``U_lu``:
   
   
   .. code-block:: csharp
   
      SparseMatrix B = Bucky(), L, U;
      Spy(B, 1e-15);
   
      // Factor B with partial pivoting
      B.MakeLU();
      L = B.L_lu;
      U = B.U_lu;
   
      var pT = B.pi.T;
      Spy(L[pT, ..], 1e-15);
      Spy(U, 1e-15);
      Spy(pT * L * U, 1e-15);
      Spy(L[pT, ..] * U, 1e-15);
      Spy(L, 1e-15);
      Spy(U, 1e-15);
   


.. admonition:: Example 3 :  Solving a Large SPD Sparse System with Conjugate Gradient (ConjGrad)

   Assemble a :math:`20\,001 \times 20\,001` symmetric positive-definite tridiagonal sparse matrix in coordinate (COO) format and solve :math:`A x = b` iteratively using ``ConjGrad``:
   
   
   .. code-block:: csharp
   
      int N = 2001;
      double tol = 1e-6, v = N / 2;
      ColVec b = Ones(N);
      int maxiter = 1000;
   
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
      var Output = ConjGrad(A, b, tol, maxiter);
      var t2 = toc();
   
      Console.WriteLine($"ConjGrad converged in {t2:F4} sec");
   
   
   

Ouput

   
   .. terminal::
   
      ConjGrad converged in 0.1552 sec


.. admonition:: Example 4 :  Solving a Large Sparse System with GMRES (GenMinRes)

   Solve the same :math:`20\,001 \times 20\,001` sparse linear system using the Generalized Minimal Residual method (``GenMinRes``), which generalizes Krylov subspace projection to non-symmetric sparse operators:
   
   
   .. code-block:: csharp
   
      int N = 2001;
      double tol = 1e-6, v = N / 2;
      ColVec b = Ones(N);
      int maxiter = 1000;
   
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
      var Output = GenMinRes(A, b, tol, maxiter);
      var t2 = toc();
   
      Console.WriteLine($"GenMinRes converged in {t2:F4} sec");
   
   
   

Ouput

   
   .. terminal::
   
      GenMinRes converged in 9.7036 sec

