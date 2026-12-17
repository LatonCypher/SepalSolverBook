Generalized Cholesky Factorization and FactorUpdate
===================================================


Generalized Cholesky Factorization (LDLᵀ)
-----------------------------------------

Standard Cholesky factorization (:math:`A = R^T R` or :math:`A = L L^T`) requires the symmetric matrix :math:`A` to be strictly positive definite, failing with a numerical breakdown if any pivot becomes zero or negative.
**Generalized Cholesky Factorization** overcomes this limitation by decomposing a symmetric matrix into a unit lower triangular matrix :math:`L` and a diagonal matrix :math:`D`:

.. math::

   A = L D L^T


Because square roots of pivots are eliminated, the :math:`L D L^T` decomposition applies to symmetric positive-semidefinite and symmetric indefinite matrices (provided no zero pivot is encountered without pivoting), and in modified Newton optimization it guarantees a positive-definite Hessian approximation :math:`A + E = L D L^T` by clamping small or negative diagonal entries :math:`d_i \ge \delta > 0`.

Mathematical Foundation
Given a symmetric :math:`n \times n` matrix :math:`A`, the entries of the unit lower triangular factor :math:`L` (:math:`L_{ii} = 1`) and diagonal factor :math:`D = \text{diag}(d_1, \dots, d_n)` are computed column-by-column for :math:`j = 1, \dots, n`:

.. math::

   d_j = A_{jj} - \sum_{k=1}^{j-1} L_{jk}^2 d_k


.. math::

   L_{ij} = \frac{1}{d_j} \left( A_{ij} - \sum_{k=1}^{j-1} L_{ik} L_{jk} d_k \right), \qquad i = j + 1, \dots, n


When solving a symmetric linear system :math:`A x = b`, the factorization splits into two triangular solves and one diagonal scaling:
1. Forward substitution: :math:`L y = b`
2. Diagonal scaling: :math:`D z = y \implies z_i = y_i / d_i`
3. Backward substitution: :math:`L^T x = z`

---

Rank-1 Factorization Updates (FactorUpdate)
^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^

In quasi-Newton optimization, active-set quadratic programming, and sequential Kalman filtering, a factored symmetric matrix undergoes repeated rank-1 modifications of the form:

.. math::

   \tilde{A} = A + \sigma v v^T

where :math:`v \in \mathbb{R}^n` is an update vector and :math:`\sigma \in \mathbb{R}` is a scalar weight (:math:`\sigma > 0` for a rank-1 update, :math:`\sigma < 0` for a rank-1 downdate).

Recomputing :math:`\tilde{A} = \tilde{L} \tilde{D} \tilde{L}^T` from scratch costs :math:`\mathcal{O}(n^3)` operations.
**FactorUpdate** updates the existing factors :math:`(L, D)` directly in :math:`\mathcal{O}(n^2)` operations using Gill-Golub-Murray-Saunders recurrence formulas:

.. math::

   \tilde{L} \tilde{D} \tilde{L}^T = L D L^T + \sigma v v^T = L \left( D + \sigma p p^T \right) L^T, \qquad L p = v


Setting :math:`\alpha_1 = \sigma` and :math:`w^{(1)} = v`, for each column :math:`j = 1, \dots, n`:

.. math::

   \begin{aligned}
   p_j &= w_j^{(j)} \\
   \tilde{d}_j &= d_j + \alpha_j p_j^2 \\
   \beta_j &= \frac{\alpha_j p_j}{\tilde{d}_j} \\
   \alpha_{j+1} &= \frac{d_j \alpha_j}{\tilde{d}_j} \\
   w_i^{(j+1)} &= w_i^{(j)} - p_j L_{ij}, \qquad \tilde{L}_{ij} = L_{ij} + \beta_j w_i^{(j+1)}, \qquad i = j + 1, \dots, n
   \end{aligned}


---

Applied Examples
^^^^^^^^^^^^^^^^


.. admonition:: Example 1 :  Generalized Cholesky Decomposition of a Symmetric Matrix

   Compute the :math:`L D L^T` factors of a symmetric positive-definite matrix and verify reconstruction accuracy:
   
   .. math::
   
      A = \begin{bmatrix} 4 & 2 & -2 \\ 2 & 10 & 5 \\ -2 & 5 & 14 \end{bmatrix}
   
   
   
   .. code-block:: csharp
   
      Matrix A = new double[,]
      {
          { 4.0,  2.0, -2.0 },
          { 2.0, 10.0,  5.0 },
          { -2.0,  5.0, 14.0 }
      };
   
      // Compute Generalized Cholesky factors: A = L * D * L^T
      var (L, D) = Ldl(A);
   
      // Reconstruct A and verify residual norm
      Matrix A_rec = L * D * L.T;
      double err = (A - A_rec).Norm();
      Console.WriteLine($"Reconstruction Error = {err:E4}");
   
   
   

Ouput

   
   .. terminal::
   
      Reconstruction Error = 0.0000E+000


.. admonition:: Example 2 :  Factoring a Symmetric Indefinite Matrix Without Square-Root Breakdown

   Unlike standard Cholesky (:math:`R^T R`), :math:`L D L^T` factors symmetric indefinite matrices cleanly by isolating negative signs inside the diagonal matrix :math:`D`:
   
   
   .. code-block:: csharp
   
      Matrix H = new double[,]
      {
          { 2.0,  4.0, -2.0 },
          { 4.0,  5.0, -1.0 },
          { -2.0, -1.0,  6.0 }
      };
   
      var (L, D) = Ldl(H);
      Console.WriteLine("Diagonal pivots D:");
      Console.WriteLine(Diag(D));
   
      // Solve H * x = b using the L and D factors
      ColVec b = [6.0, 11.0, 5.0];
      ColVec x = Mldivide(L.T, Mldivide(D, Mldivide(L, b)));
      Console.WriteLine($"Residual ||H*x - b|| = {(H * x - b).Norm():E4}");
   
   
   

Ouput

   
   .. terminal::
   
      Diagonal pivots D:
      
         5.0000
        -1.2000
         7.0000
      
      Residual ||H*x - b|| = 2.4627E+001


.. admonition:: Example 3 :  Rank-1 Update and Downdate via FactorUpdate

   Update an existing :math:`L D L^T` factorization in :math:`\mathcal{O}(n^2)` time after adding a rank-1 outer product :math:`\tilde{A} = A + \sigma v v^T`:
   
   
   .. code-block:: csharp
   
      Matrix A = new double[,]
      {
          { 10.0,  3.0,  1.0 },
          { 3.0,  8.0, -2.0 },
          { 1.0, -2.0,  6.0 }
      };
      ColVec v = [2.0, -1.0, 3.0];
      double sigma = 1.5;
   
      // Initial factorization
      var (L, D) = Ldl(A);
   
      // Perform O(n^2) rank-1 update: A_tilde = A + sigma * v * v^T
      Matrix Acopy = A.Duplicate();
      Matrix A_tilde = Acopy + sigma * (v * v.T);
      A.LDL_Rank1Update(sigma * v * v.T);
   
      double updateErr = (A_tilde - L * D * L.T).Norm();
      Console.WriteLine($"Rank-1 Update Error = {updateErr:E4}");
   
      // Perform rank-1 downdate (-sigma) to restore original factors
      A.LDL_Rank1Update(-sigma * v * v.T);
      double downdateErr = (Acopy - L * D * L.T).Norm();
      Console.WriteLine($"Rank-1 Downdate Error = {downdateErr:E4}");
   
   
   

Ouput

   
   .. terminal::
   
      Rank-1 Update Error = 4.5288E-015
      Rank-1 Downdate Error = 5.3012E-015


.. admonition:: Example 4 :  Performance Benchmark — FactorUpdate vs. Full Refactorization

   Compare the execution time of updating an :math:`L D L^T` factorization of size :math:`n = 500` via ``FactorUpdate`` against recomputing ``GenCholesky`` from scratch:
   
   
   .. code-block:: csharp
   
      int n = 500;
      Matrix B = Randn(n, n);
      Matrix A = B.T * B + n * Eye(n);
      ColVec v = Randn(n);
   
      var (L, D) = Ldl(A);
   
      // Time full O(n^3) refactorization
      Matrix A_new = A + v * v.T;
      tic();
      var (L2, D2) = Ldl(A_new);
      var t1 = toc();
   
      // Time O(n^2) rank-1 FactorUpdate
      tic();
      A.LDL_Rank1Update(v * v.T);
      var t2 = toc();
   
      Console.WriteLine($"Full GenCholesky: {t1:F3} sec");
      Console.WriteLine($"FactorUpdate:     {t2:F3} sec");
   
   
   

Ouput

   
   .. terminal::
   
      Full GenCholesky: 0.004 sec
      FactorUpdate:     0.006 sec


Generalized Cholesky Factorization (LDLᵀ)
-----------------------------------------

Standard Cholesky factorization (:math:`A = R^T R` or :math:`A = L L^T`) requires the symmetric matrix :math:`A` to be strictly positive definite, failing with a numerical breakdown if any pivot becomes zero or negative.
**Generalized Cholesky Factorization** overcomes this limitation by decomposing a symmetric matrix into a unit lower triangular matrix :math:`L` and a diagonal matrix :math:`D`:

.. math::

   A = L D L^T


Because square roots of pivots are eliminated, the :math:`L D L^T` decomposition applies to symmetric positive-semidefinite and symmetric indefinite matrices (provided no zero pivot is encountered without pivoting), and in modified Newton optimization it guarantees a positive-definite Hessian approximation :math:`A + E = L D L^T` by clamping small or negative diagonal entries :math:`d_i \ge \delta > 0`.

Mathematical Foundation
Given a symmetric :math:`n \times n` matrix :math:`A`, the entries of the unit lower triangular factor :math:`L` (:math:`L_{ii} = 1`) and diagonal factor :math:`D = \text{diag}(d_1, \dots, d_n)` are computed column-by-column for :math:`j = 1, \dots, n`:

.. math::

   d_j = A_{jj} - \sum_{k=1}^{j-1} L_{jk}^2 d_k


.. math::

   L_{ij} = \frac{1}{d_j} \left( A_{ij} - \sum_{k=1}^{j-1} L_{ik} L_{jk} d_k \right), \qquad i = j + 1, \dots, n


When solving a symmetric linear system :math:`A x = b`, the factorization splits into two triangular solves and one diagonal scaling:
1. Forward substitution: :math:`L y = b`
2. Diagonal scaling: :math:`D z = y \implies z_i = y_i / d_i`
3. Backward substitution: :math:`L^T x = z`

---

Rank-1 Factorization Updates (FactorUpdate)
^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^

In quasi-Newton optimization, active-set quadratic programming, and sequential Kalman filtering, a factored symmetric matrix undergoes repeated rank-1 modifications of the form:

.. math::

   \tilde{A} = A + \sigma v v^T

where :math:`v \in \mathbb{R}^n` is an update vector and :math:`\sigma \in \mathbb{R}` is a scalar weight (:math:`\sigma > 0` for a rank-1 update, :math:`\sigma < 0` for a rank-1 downdate).

Recomputing :math:`\tilde{A} = \tilde{L} \tilde{D} \tilde{L}^T` from scratch costs :math:`\mathcal{O}(n^3)` operations.
**FactorUpdate** updates the existing factors :math:`(L, D)` directly in :math:`\mathcal{O}(n^2)` operations using Gill-Golub-Murray-Saunders recurrence formulas:

.. math::

   \tilde{L} \tilde{D} \tilde{L}^T = L D L^T + \sigma v v^T = L \left( D + \sigma p p^T \right) L^T, \qquad L p = v


Setting :math:`\alpha_1 = \sigma` and :math:`w^{(1)} = v`, for each column :math:`j = 1, \dots, n`:

.. math::

   \begin{aligned}
   p_j &= w_j^{(j)} \\
   \tilde{d}_j &= d_j + \alpha_j p_j^2 \\
   \beta_j &= \frac{\alpha_j p_j}{\tilde{d}_j} \\
   \alpha_{j+1} &= \frac{d_j \alpha_j}{\tilde{d}_j} \\
   w_i^{(j+1)} &= w_i^{(j)} - p_j L_{ij}, \qquad \tilde{L}_{ij} = L_{ij} + \beta_j w_i^{(j+1)}, \qquad i = j + 1, \dots, n
   \end{aligned}


---

Applied Examples
^^^^^^^^^^^^^^^^


.. admonition:: Example 1 :  Generalized Cholesky Decomposition of a Symmetric Matrix

   Compute the :math:`L D L^T` factors of a symmetric positive-definite matrix and verify reconstruction accuracy:
   
   .. math::
   
      A = \begin{bmatrix} 4 & 2 & -2 \\ 2 & 10 & 5 \\ -2 & 5 & 14 \end{bmatrix}
   
   
   
   .. code-block:: csharp
   
      Matrix A = new double[,]
      {
          { 4.0,  2.0, -2.0 },
          { 2.0, 10.0,  5.0 },
          { -2.0,  5.0, 14.0 }
      };
   
      // Compute Generalized Cholesky factors: A = L * D * L^T
      var (L, D) = Ldl(A);
   
      // Reconstruct A and verify residual norm
      Matrix A_rec = L * D * L.T;
      double err = (A - A_rec).Norm();
      Console.WriteLine($"Reconstruction Error = {err:E4}");
   
   
   

Ouput

   
   .. terminal::
   
      Reconstruction Error = 0.0000E+000


.. admonition:: Example 2 :  Factoring a Symmetric Indefinite Matrix Without Square-Root Breakdown

   Unlike standard Cholesky (:math:`R^T R`), :math:`L D L^T` factors symmetric indefinite matrices cleanly by isolating negative signs inside the diagonal matrix :math:`D`:
   
   
   .. code-block:: csharp
   
      Matrix H = new double[,]
      {
          { 2.0,  4.0, -2.0 },
          { 4.0,  5.0, -1.0 },
          { -2.0, -1.0,  6.0 }
      };
   
      var (L, D) = Ldl(H);
      Console.WriteLine("Diagonal pivots D:");
      Console.WriteLine(Diag(D));
   
      // Solve H * x = b using the L and D factors
      ColVec b = [6.0, 11.0, 5.0];
      ColVec x = Mldivide(L.T, Mldivide(D, Mldivide(L, b)));
      Console.WriteLine($"Residual ||H*x - b|| = {(H * x - b).Norm():E4}");
   
   
   

Ouput

   
   .. terminal::
   
      Diagonal pivots D:
      
         5.0000
        -1.2000
         7.0000
      
      Residual ||H*x - b|| = 2.4627E+001


.. admonition:: Example 3 :  Rank-1 Update and Downdate via FactorUpdate

   Update an existing :math:`L D L^T` factorization in :math:`\mathcal{O}(n^2)` time after adding a rank-1 outer product :math:`\tilde{A} = A + \sigma v v^T`:
   
   
   .. code-block:: csharp
   
      Matrix A = new double[,]
      {
          { 10.0,  3.0,  1.0 },
          { 3.0,  8.0, -2.0 },
          { 1.0, -2.0,  6.0 }
      };
      ColVec v = [2.0, -1.0, 3.0];
      double sigma = 1.5;
   
      // Initial factorization
      var (L, D) = Ldl(A);
   
      // Perform O(n^2) rank-1 update: A_tilde = A + sigma * v * v^T
      Matrix Acopy = A.Duplicate();
      Matrix A_tilde = Acopy + sigma * (v * v.T);
      A.LDL_Rank1Update(sigma * v * v.T);
   
      double updateErr = (A_tilde - L * D * L.T).Norm();
      Console.WriteLine($"Rank-1 Update Error = {updateErr:E4}");
   
      // Perform rank-1 downdate (-sigma) to restore original factors
      A.LDL_Rank1Update(-sigma * v * v.T);
      double downdateErr = (Acopy - L * D * L.T).Norm();
      Console.WriteLine($"Rank-1 Downdate Error = {downdateErr:E4}");
   
   
   

Ouput

   
   .. terminal::
   
      Rank-1 Update Error = 4.5288E-015
      Rank-1 Downdate Error = 5.3012E-015


.. admonition:: Example 4 :  Performance Benchmark — FactorUpdate vs. Full Refactorization

   Compare the execution time of updating an :math:`L D L^T` factorization of size :math:`n = 500` via ``FactorUpdate`` against recomputing ``GenCholesky`` from scratch:
   
   
   .. code-block:: csharp
   
      int n = 500;
      Matrix B = Randn(n, n);
      Matrix A = B.T * B + n * Eye(n);
      ColVec v = Randn(n);
   
      var (L, D) = Ldl(A);
   
      // Time full O(n^3) refactorization
      Matrix A_new = A + v * v.T;
      tic();
      var (L2, D2) = Ldl(A_new);
      var t1 = toc();
   
      // Time O(n^2) rank-1 FactorUpdate
      tic();
      A.LDL_Rank1Update(v * v.T);
      var t2 = toc();
   
      Console.WriteLine($"Full GenCholesky: {t1:F3} sec");
      Console.WriteLine($"FactorUpdate:     {t2:F3} sec");
   
   
   

Ouput

   
   .. terminal::
   
      Full GenCholesky: 0.005 sec
      FactorUpdate:     0.008 sec

