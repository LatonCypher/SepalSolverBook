
Inverse Problems
################

Inverse problems sit at the heart of scientific computing and engineering: given indirect, noisy measurements of a physical system, recover the hidden internal parameters, initial states, or boundary conditions that produced them. Whereas **forward modeling** maps known causes to observable effects through a governing mathematical operator, **inverse modeling** reverses that mapping—turning field data, sensor readings, or experimental logs into quantitative physical insight.

From subsurface reservoir characterization and medical tomography to non-destructive structural testing and parameter identification in differential equations, inverse problems are typically **ill-posed** in the sense of Hadamard: solutions may fail to exist, fail to be unique, or amplify tiny measurement errors by orders of magnitude. Naive matrix inversion or unregularized least-squares fitting therefore breaks down rapidly in the presence of realistic noise, demanding principled regularization and numerically stable solvers.

In this chapter, we develop the mathematical foundations of discrete inverse problems and implement practical solution workflows in SepalSolver. We examine singular-value diagnostics and ill-conditioning, quadratic Tikhonov and edge-preserving Total Variation regularization, principled parameter selection via the L-curve, and nonlinear parameter estimation for dynamical systems governed by ODEs and PDEs.




.. toctree::

   Mathematical Foundations and Ill-Posedness
   Linear Inverse Problems and Classical Regularization
   Sparsity-Promoting and Total Variation Regularization
   Nonlinear Inverse Problems and Parameter Identification
   Inverse Problems in Differential Equations (History Matching and Source Recovery)
   Uncertainty Quantification and Posterior Analysis
   Applied Engineering Case Study  Transient Well-Test Rate Deconvolution
   Exercise
