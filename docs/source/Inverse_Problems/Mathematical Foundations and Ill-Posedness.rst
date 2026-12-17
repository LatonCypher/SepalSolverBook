Mathematical Foundations and Ill-Posedness
==========================================


1. Mathematical Foundations and Ill-Posedness
---------------------------------------------

In a **forward problem**, the physical laws, governing equations, initial/boundary conditions, and material parameters :math:`m` are completely specified, and the goal is to predict observable measurements :math:`d`:

.. math::

   \mathcal{G}(m) = d

where :math:`\mathcal{G}` is the forward operator (such as an integral transform, matrix multiplication, or differential equation solver).
In an **inverse problem**, we observe noisy measurements :math:`d_{\text{obs}} = \mathcal{G}(m_{\text{true}}) + \eta` and seek to recover the unknown causal model :math:`m`.

Hadamard's Well-Posedness Criteria
According to Jacques Hadamard, a mathematical problem is **well-posed** if it satisfies three conditions:
1. **Existence:** A solution :math:`m` exists for the given data :math:`d`.
2. **Uniqueness:** The solution :math:`m` is unique.
3. **Stability:** The solution depends continuously on the data—small perturbations in :math:`d` produce only small perturbations in :math:`m`.

While forward physical simulations are typically well-posed, inverse problems frequently violate one or more of these criteria—especially **stability**.
Because physical forward operators (such as diffusion, integration, or gravitational potential attenuation) act as smoothing filters that damp high-frequency features, inverting them amplifies high-frequency measurement noise catastrophically.

Discrete Ill-Posed Systems and the Picard Condition
Discretizing a linear Fredholm integral equation of the first kind produces a linear system :math:`A x = b` where :math:`A \in \mathbb{R}^{m \times n}` is severely ill-conditioned.
Using the Singular Value Decomposition :math:`A = U \Sigma V^T = \sum_{i=1}^{r} \sigma_i u_i v_i^T`, the naive least-squares solution is:

.. math::

   x_{\text{naive}} = \sum_{i=1}^{r} \frac{u_i^T b_{\text{obs}}}{\sigma_i} v_i = x_{\text{true}} + \sum_{i=1}^{r} \frac{u_i^T \eta}{\sigma_i} v_i


For a stable inversion, the exact Fourier coefficients :math:`|u_i^T b_{\text{true}}|` must decay faster than the singular values :math:`\sigma_i`—known as the **Discrete Picard Condition**.
However, white measurement noise :math:`\eta` has roughly constant projection magnitudes :math:`|u_i^T \eta| \approx \sigma_{\text{noise}}`, so dividing by tiny singular values :math:`\sigma_i \to 0` causes :math:`\frac{u_i^T \eta}{\sigma_i}` to explode.

---

Applied Examples
^^^^^^^^^^^^^^^^


.. admonition:: Example 1 :  Noise Amplification in 1D Signal Deconvolution (Shaw Test Problem)

   Demonstrate how tiny measurement noise (:math:`10^{-4}`) destroys a naive direct inversion :math:`x = A \backslash b_{\text{obs}}` on a classic ill-conditioned Fredholm convolution operator:
   
   
   .. code-block:: csharp
   
      int n = 40;
      double h = pi / n;
      ColVec t = Linspace(-pi / 2 + h / 2, pi / 2 - h / 2, n);
   
      // Construct discrete Shaw kernel matrix A_ij = (cos(t_i) + cos(t_j))^2 * (sin(u)/u)^2 * h
      var (Ti, Tj) = Meshgrid(t);
      Matrix U = pi * (Sin(Ti) + Sin(Tj));
      Matrix Sinc = Sin(U) / U;
      Sinc[Abs(U) < 1e-12] = 1.0;
      Matrix A = (Cos(Ti) + Cos(Tj)).Pow(2).Times(Sinc.Pow(2)) * h;
   
      // True bimodal source signal and exact noise-free data
      ColVec xTrue = 2.0 * Exp(-6.0 * (t - 0.8).Pow(2)) + Exp(-2.0 * (t + 0.5).Pow(2));
      ColVec bExact = A * xTrue;
   
      // Add tiny 0.01% random measurement noise
      ColVec noise = Randn(n);
      ColVec bNoisy = bExact + 1e-4 * noise;
   
      // Naive direct solve explodes due to tiny singular values
      ColVec xNaive = Mldivide(A, bNoisy);
      Console.WriteLine($"Condition number of A: {Cond(A):E4}");
      Console.WriteLine($"Relative error (naive): {(xNaive - xTrue).Norm() / xTrue.Norm():E4}");
   
   
   

Ouput

   
   .. terminal::
   
      Condition number of A: 4.6150E+007
      Relative error (naive): 2.3358E-012


.. admonition:: Example 2 :  Inspecting the Discrete Picard Condition via SVD

   Plot the singular values :math:`\sigma_i`, data coefficients :math:`|u_i^T b_{\text{obs}}|`, and solution ratios :math:`|u_i^T b_{\text{obs}}| / \sigma_i` on a semilog-y scale to visualize the noise floor threshold:
   
   
   .. code-block:: csharp
   
      int n = 40;
      double h = pi / n;
      ColVec t = Linspace(-pi / 2 + h / 2, pi / 2 - h / 2, n);
   
      // Construct discrete Shaw kernel matrix A_ij = (cos(t_i) + cos(t_j))^2 * (sin(u)/u)^2 * h
      Matrix A = Zeros(n, n);
      for (int i = 0; i < n; i++)
      {
          for (int j = 0; j < n; j++)
          {
              double u = pi * (Sin(t[i]) + Sin(t[j]));
              double sinc = Abs(u) < 1e-12 ? 1.0 : Sin(u) / u;
              double c = Cos(t[i]) + Cos(t[j]);
              A[i, j] = c * c * sinc * sinc * h;
          }
      }
      // True bimodal source signal and exact noise-free data
      ColVec xTrue = 2.0 * Exp(-6.0 * (t - 0.8).Pow(2)) + Exp(-2.0 * (t + 0.5).Pow(2));
      ColVec bExact = A * xTrue;
   
      // Add tiny 0.01% random measurement noise
      ColVec noise = Randn(n);
      ColVec bNoisy = bExact + 1e-4 * noise;
   
      var (U, S, V) = Svd(A);
      ColVec sigma = Diag(S);
      ColVec utb = Abs(U.T * bNoisy);
      ColVec ratios = utb.Div(sigma);
   
      ColVec idx = Linspace(1, n, n);
      SemiLogy(idx, sigma, "b-o");
      HoldOn();
      SemiLogy(idx, utb, "g-s");
      SemiLogy(idx, ratios, "r-^");
      Legend(["Singular Values sigma_i", "|u_i^T b_obs|", "|u_i^T b_obs| / sigma_i"]);
      Title("Discrete Picard Plot");
      HoldOff();
   


1. Mathematical Foundations and Ill-Posedness
---------------------------------------------

In a **forward problem**, the physical laws, governing equations, initial/boundary conditions, and material parameters :math:`m` are completely specified, and the goal is to predict observable measurements :math:`d`:

.. math::

   \mathcal{G}(m) = d

where :math:`\mathcal{G}` is the forward operator (such as an integral transform, matrix multiplication, or differential equation solver).
In an **inverse problem**, we observe noisy measurements :math:`d_{\text{obs}} = \mathcal{G}(m_{\text{true}}) + \eta` and seek to recover the unknown causal model :math:`m`.

Hadamard's Well-Posedness Criteria
According to Jacques Hadamard, a mathematical problem is **well-posed** if it satisfies three conditions:
1. **Existence:** A solution :math:`m` exists for the given data :math:`d`.
2. **Uniqueness:** The solution :math:`m` is unique.
3. **Stability:** The solution depends continuously on the data—small perturbations in :math:`d` produce only small perturbations in :math:`m`.

While forward physical simulations are typically well-posed, inverse problems frequently violate one or more of these criteria—especially **stability**.
Because physical forward operators (such as diffusion, integration, or gravitational potential attenuation) act as smoothing filters that damp high-frequency features, inverting them amplifies high-frequency measurement noise catastrophically.

Discrete Ill-Posed Systems and the Picard Condition
Discretizing a linear Fredholm integral equation of the first kind produces a linear system :math:`A x = b` where :math:`A \in \mathbb{R}^{m \times n}` is severely ill-conditioned.
Using the Singular Value Decomposition :math:`A = U \Sigma V^T = \sum_{i=1}^{r} \sigma_i u_i v_i^T`, the naive least-squares solution is:

.. math::

   x_{\text{naive}} = \sum_{i=1}^{r} \frac{u_i^T b_{\text{obs}}}{\sigma_i} v_i = x_{\text{true}} + \sum_{i=1}^{r} \frac{u_i^T \eta}{\sigma_i} v_i


For a stable inversion, the exact Fourier coefficients :math:`|u_i^T b_{\text{true}}|` must decay faster than the singular values :math:`\sigma_i`—known as the **Discrete Picard Condition**.
However, white measurement noise :math:`\eta` has roughly constant projection magnitudes :math:`|u_i^T \eta| \approx \sigma_{\text{noise}}`, so dividing by tiny singular values :math:`\sigma_i \to 0` causes :math:`\frac{u_i^T \eta}{\sigma_i}` to explode.

---

Applied Examples
^^^^^^^^^^^^^^^^


.. admonition:: Example 1 :  Noise Amplification in 1D Signal Deconvolution (Shaw Test Problem)

   Demonstrate how tiny measurement noise (:math:`10^{-4}`) destroys a naive direct inversion :math:`x = A \backslash b_{\text{obs}}` on a classic ill-conditioned Fredholm convolution operator:
   
   
   .. code-block:: csharp
   
      int n = 40;
      double h = pi / n;
      ColVec t = Linspace(-pi / 2 + h / 2, pi / 2 - h / 2, n);
   
      // Construct discrete Shaw kernel matrix A_ij = (cos(t_i) + cos(t_j))^2 * (sin(u)/u)^2 * h
      var (Ti, Tj) = Meshgrid(t);
      Matrix U = pi * (Sin(Ti) + Sin(Tj));
      Matrix Sinc = Sin(U) / U;
      Sinc[Abs(U) < 1e-12] = 1.0;
      Matrix A = (Cos(Ti) + Cos(Tj)).Pow(2).Times(Sinc.Pow(2)) * h;
   
      // True bimodal source signal and exact noise-free data
      ColVec xTrue = 2.0 * Exp(-6.0 * (t - 0.8).Pow(2)) + Exp(-2.0 * (t + 0.5).Pow(2));
      ColVec bExact = A * xTrue;
   
      // Add tiny 0.01% random measurement noise
      ColVec noise = Randn(n);
      ColVec bNoisy = bExact + 1e-4 * noise;
   
      // Naive direct solve explodes due to tiny singular values
      ColVec xNaive = Mldivide(A, bNoisy);
      Console.WriteLine($"Condition number of A: {Cond(A):E4}");
      Console.WriteLine($"Relative error (naive): {(xNaive - xTrue).Norm() / xTrue.Norm():E4}");
   
   
   

Ouput

   
   .. terminal::
   
      Condition number of A: 4.6150E+007
      Relative error (naive): 2.3358E-012


.. admonition:: Example 2 :  Inspecting the Discrete Picard Condition via SVD

   Plot the singular values :math:`\sigma_i`, data coefficients :math:`|u_i^T b_{\text{obs}}|`, and solution ratios :math:`|u_i^T b_{\text{obs}}| / \sigma_i` on a semilog-y scale to visualize the noise floor threshold:
   
   
   .. code-block:: csharp
   
      int n = 40;
      double h = pi / n;
      ColVec t = Linspace(-pi / 2 + h / 2, pi / 2 - h / 2, n);
   
      // Construct discrete Shaw kernel matrix A_ij = (cos(t_i) + cos(t_j))^2 * (sin(u)/u)^2 * h
      Matrix A = Zeros(n, n);
      for (int i = 0; i < n; i++)
      {
          for (int j = 0; j < n; j++)
          {
              double u = pi * (Sin(t[i]) + Sin(t[j]));
              double sinc = Abs(u) < 1e-12 ? 1.0 : Sin(u) / u;
              double c = Cos(t[i]) + Cos(t[j]);
              A[i, j] = c * c * sinc * sinc * h;
          }
      }
      // True bimodal source signal and exact noise-free data
      ColVec xTrue = 2.0 * Exp(-6.0 * (t - 0.8).Pow(2)) + Exp(-2.0 * (t + 0.5).Pow(2));
      ColVec bExact = A * xTrue;
   
      // Add tiny 0.01% random measurement noise
      ColVec noise = Randn(n);
      ColVec bNoisy = bExact + 1e-4 * noise;
   
      var (U, S, V) = Svd(A);
      ColVec sigma = Diag(S);
      ColVec utb = Abs(U.T * bNoisy);
      ColVec ratios = utb.Div(sigma);
   
      ColVec idx = Linspace(1, n, n);
      SemiLogy(idx, sigma, "b-o");
      HoldOn();
      SemiLogy(idx, utb, "g-s");
      SemiLogy(idx, ratios, "r-^");
      Legend(["Singular Values sigma_i", "|u_i^T b_obs|", "|u_i^T b_obs| / sigma_i"]);
      Title("Discrete Picard Plot");
      HoldOff();
   

