
Exercises: Partial Differential Equations
=========================================

These 20 exercises test your mastery of solving 1D parabolic and elliptic PDEs
via ``Pdepe``, coupled PDE-ODE systems, Method of Lines (MOL) spatial
discretization paired with SepalSolver ODE/DAE engines (``Ode45``, ``Ode43s``,
``Ode85s``, ``Ode43a``), finite-difference and spectral discretizations for 2D
steady-state and transient PDEs, and animated wave and diffusion visualizations
covered in Chapter 11.

Exercise 1: 1D Transient Heat Equation in Slab, Cylindrical, and Spherical Coordinates (Guided)
-----------------------------------------------------------------------------------------------

Solve the 1D transient heat conduction equation across planar (:math:`m = 0`),
cylindrical (:math:`m = 1`), and spherical (:math:`m = 2`) geometries using
SepalSolver's ``Pdepe`` solver:


.. math::

   \frac{\partial u}{\partial t} = \frac{1}{x^m} \frac{\partial}{\partial x}\left(x^m \frac{\partial u}{\partial x}\right), \qquad x \in [0, 1], \qquad t \in [0, 0.5]


subject to initial condition :math:`u(x, 0) = 1`, symmetry at :math:`x = 0`
(:math:`\frac{\partial u}{\partial x}(0, t) = 0`), and Dirichlet cooling
:math:`u(1, t) = 0`.


.. code-block:: csharp

   // Step 1: Build a spatial mesh 'xMesh' of 51 points on [0, 1] and a time output
   //         grid 'tSpan' of 25 points on [0, 0.5].

   // Step 2: Define the PDE coefficient delegate returning (c = 1, f = dudx, s = 0),
   //         initial condition ic(x) = 1.0, and boundary condition delegate enforcing
   //         zero flux at x = 0 and u = 0 at x = 1.

   // Step 3: Call Pdepe for symmetry parameter m = 0, m = 1, and m = 2.

   // Step 4: Plot the center temperature u(0, t) vs. t for all three geometries on
   //         one figure and observe faster cooling as m increases from 0 to 2.


Exercise 2: Analytical Fourier Series Verification of 1D Heat Diffusion
-----------------------------------------------------------------------

Solve the 1D heat equation :math:`u_t = \alpha u_{xx}` (:math:`\alpha = 0.25`)
on :math:`x \in [0, 1]` with initial temperature :math:`u(x, 0) = \sin(\pi x) + 0.5\sin(3\pi x)`
and homogeneous Dirichlet boundaries :math:`u(0, t) = u(1, t) = 0` over
:math:`t \in [0, 0.5]` using ``Pdepe``. Compare the numerical solution at
:math:`t = 0.2` and :math:`t = 0.5` against the exact analytical series
:math:`u_{\text{exact}}(x, t) = e^{-\alpha \pi^2 t}\sin(\pi x) + 0.5 e^{-9\alpha \pi^2 t}\sin(3\pi x)`
and report the maximum nodal error.

Exercise 3: Robin (Convective) Boundary Condition in Cooling Fin (Guided)
-------------------------------------------------------------------------

Model transient cooling of a 1D rod (:math:`x \in [0, 1]`) initially at
:math:`u(x, 0) = 100^\circ\text{C}`, insulated at :math:`x = 0`
(:math:`u_x(0, t) = 0`), and losing heat by Newton convection at :math:`x = 1`
into ambient fluid at :math:`u_\infty = 20^\circ\text{C}`:


.. math::

   -k \frac{\partial u}{\partial x}(1, t) = h \left(u(1, t) - u_\infty\right)



.. code-block:: csharp

   // Step 1: Set thermal conductivity k = 1.0, heat transfer coefficient h = 5.0,
   //         and ambient temperature u_inf = 20.0.

   // Step 2: Encode the right boundary condition in Pdepe's standard form
   //         p_R(x, t, u) + q_R(x, t) * f(x, t, u, dudx) = 0, where f = k * dudx,
   //         p_R = h * (u - u_inf), and q_R = 1.0.

   // Step 3: Solve on x in [0, 1], t in [0, 1.5] using Pdepe(0, ...) and plot spatial
   //         temperature profiles at t = 0.05, 0.2, 0.6, and 1.5.


Exercise 4: Advection-Diffusion Transport and Péclet Number Effects
-------------------------------------------------------------------

Solve the 1D contaminant advection-diffusion equation on :math:`x \in [0, 1]`:


.. math::

   \frac{\partial C}{\partial t} = D \frac{\partial^2 C}{\partial x^2} - v \frac{\partial C}{\partial x}, \qquad C(x, 0) = e^{-100(x - 0.2)^2}


with :math:`C(0, t) = 0`, :math:`\frac{\partial C}{\partial x}(1, t) = 0`,
advection velocity :math:`v = 1.0`, and diffusivity :math:`D \in \{0.05, 0.005\}`
over :math:`t \in [0, 0.6]` using ``Pdepe`` on a fine mesh of 151 nodes. Compare
diffusion-dominated (:math:`Pe = 20`) versus advection-dominated (:math:`Pe = 200`)
plume propagation.

Exercise 5: Nonlinear Burgers' Equation and Shock Steepening (Guided)
---------------------------------------------------------------------

Solve the viscous Burgers' equation, which combines nonlinear convective
steepening with viscous diffusion:


.. math::

   \frac{\partial u}{\partial t} + u \frac{\partial u}{\partial x} = \nu \frac{\partial^2 u}{\partial x^2}, \qquad x \in [0, 1], \qquad t \in [0, 0.5]



.. code-block:: csharp

   // Step 1: Set kinematic viscosity nu = 0.01 and initial condition u(x, 0) = sin(2 * pi * x)
   //         with homogeneous Dirichlet conditions u(0, t) = u(1, t) = 0.

   // Step 2: Express Burgers' equation in flux form du/dt = d/dx(nu * dudx - 0.5 * u^2)
   //         so Pdepe's flux term is f = nu * dudx - 0.5 * u * u and source s = 0.

   // Step 3: Solve on a 121-point spatial mesh using Pdepe and plot the wave steepening
   //         into an N-wave shock layer near x = 0.5.


Exercise 6: Fisher-KPP Reaction-Diffusion Traveling Wave
--------------------------------------------------------

The Fisher-Kolmogorov-Petrovsky-Piskunov (Fisher-KPP) equation models gene
propagation and combustion fronts:


.. math::

   \frac{\partial u}{\partial t} = D \frac{\partial^2 u}{\partial x^2} + r u (1 - u), \qquad x \in [0, 20], \qquad t \in [0, 15]


With :math:`D = 0.2`, :math:`r = 1.0`, initial localized pulse
:math:`u(x, 0) = \text{sech}^2(x - 2)`, and zero-flux Neumann boundary conditions
at :math:`x = 0` and :math:`x = 20`, integrate with ``Pdepe`` and verify that
the invading front approaches the theoretical minimal wave speed
:math:`c_{\min} = 2\sqrt{Dr} \approx 0.8944`.

Exercise 7: Coupled Two-Component Brusselator Reaction-Diffusion System (Guided)
--------------------------------------------------------------------------------

Use ``Pdepe`` with a 2-component vector state :math:`\mathbf{u} = [u_1, u_2]^T`
to simulate spatial Turing pattern formation in the 1D Brusselator PDE system:


.. math::

   \begin{aligned}
   \frac{\partial u_1}{\partial t} &= D_1 \frac{\partial^2 u_1}{\partial x^2} + A - (B + 1)u_1 + u_1^2 u_2 \\
   \frac{\partial u_2}{\partial t} &= D_2 \frac{\partial^2 u_2}{\partial x^2} + B u_1 - u_1^2 u_2
   \end{aligned}



.. code-block:: csharp

   // Step 1: Set A = 1.0, B = 3.0, D1 = 0.02, D2 = 0.1 on x in [0, 1], t in [0, 10]
   //         with homogeneous Neumann (no-flux) boundaries at x = 0 and x = 1.

   // Step 2: Set initial conditions u1(x, 0) = 1.0 + 0.1 * sin(2 * pi * x) and
   //         u2(x, 0) = 3.0 + 0.1 * cos(2 * pi * x).

   // Step 3: Solve the coupled 2-equation system via Pdepe and plot spatial profiles
   //         of u1(x, 10) and u2(x, 10).


Exercise 8: Buckley-Leverett Two-Phase Reservoir Waterflooding
--------------------------------------------------------------

In petroleum reservoir engineering, immiscible displacement of oil by water
in a 1D core (:math:`x \in [0, 1]`) obeys the nonlinear conservation law
regularized by small capillary dispersion :math:`\varepsilon = 0.005`:


.. math::

   \phi \frac{\partial S_w}{\partial t} + u_T \frac{\partial f_w(S_w)}{\partial x} = \varepsilon \frac{\partial^2 S_w}{\partial x^2}, \qquad
   f_w(S_w) = \frac{S_w^2}{S_w^2 + \frac{\mu_w}{\mu_o}(1 - S_w)^2}


With porosity :math:`\phi = 0.25`, total Darcy velocity :math:`u_T = 0.1`,
viscosity ratio :math:`\mu_w / \mu_o = 0.25`, initial connate saturation
:math:`S_w(x, 0) = 0.1`, injection condition :math:`S_w(0, t) = 0.9`, and
:math:`\frac{\partial S_w}{\partial x}(1, t) = 0`, solve on :math:`t \in [0, 1.5]`
using ``Pdepe`` and plot the advancing Buckley-Leverett shock front.

Exercise 9: Coupled PDE-ODE System — Reactor Wall Heat Exchange (Guided)
------------------------------------------------------------------------

Solve a coupled PDE-ODE problem where a 1D fluid temperature field
:math:`T(x, t)` exchanges heat with a lumped-capacitance solid reactor vessel
whose uniform temperature :math:`T_w(t)` evolves according to an ODE:


.. math::

   \begin{aligned}
   \frac{\partial T}{\partial t} &= \alpha \frac{\partial^2 T}{\partial x^2} - \beta (T - T_w(t)), \qquad x \in [0, 1] \\
   \frac{dT_w}{dt} &= \gamma \int_{0}^{1} (T(x, t) - T_w(t))\,dx
   \end{aligned}



.. code-block:: csharp

   // Step 1: Discretize T(x, t) on N = 51 spatial grid points x_i using second-order
   //         central finite differences with insulated boundaries T_x(0,t) = T_x(1,t) = 0.

   // Step 2: Append T_w(t) as the (N + 1)-th state variable in a unified state vector
   //         Y = [T_0, T_1, ..., T_{N-1}, T_w]^T and evaluate the spatial integral via Trapz.

   // Step 3: Set alpha = 0.05, beta = 2.0, gamma = 1.5, T(x, 0) = 100 * cos(pi * x)^2,
   //         T_w(0) = 20.0, and integrate over t in [0, 5] using Ode43s.

   // Step 4: Verify global thermal energy conservation and plot T_w(t) alongside T(0.5, t).


Exercise 10: Coupled PDE-ODE — Moving Boundary Stefan Melting Front
-------------------------------------------------------------------

Model 1D melting of a semi-infinite phase-change slab initially at its melting
temperature :math:`T_m = 0^\circ\text{C}` with surface boundary :math:`T(0, t) = T_s = 10^\circ\text{C}`.
The liquid phase occupies :math:`0 \le x \le s(t)`, where the melt front
position :math:`s(t)` obeys the Stefan ODE :math:`\frac{ds}{dt} = -\text{Ste}\,\frac{\partial T}{\partial x}(s(t), t)`.
Transform to the fixed coordinate :math:`\xi = x / s(t) \in [0, 1]`, solve
the coupled PDE-ODE system via Method of Lines with ``Ode45`` from
:math:`s(0) = 0.05`, and verify the exact Neumann similarity law :math:`s(t) \propto \sqrt{t}`.

Exercise 11: Method of Lines (MOL) — Stiffness Scaling with Mesh Refinement (Guided)
------------------------------------------------------------------------------------

Discretize the 1D heat equation :math:`u_t = u_{xx}` on :math:`x \in [0, 1]`
with :math:`u(0, t) = u(1, t) = 0` and :math:`u(x, 0) = \sin(\pi x)` via
central finite differences on :math:`N` interior points, producing an ODE system
:math:`\dot{\mathbf{u}} = A \mathbf{u}` whose stiffness ratio scales as
:math:`\mathcal{O}(N^2)`.


.. code-block:: csharp

   // Step 1: Loop over grid resolutions N in { 20, 50, 100 } with spacing h = 1.0 / (N + 1).

   // Step 2: Assemble the N x N tridiagonal Laplacian SparseMatrix A with -2/h^2 on the
   //         main diagonal and 1/h^2 on the first sub- and super-diagonals.

   // Step 3: Integrate on [0, 0.2] using both explicit Ode45 and stiff Ode43s,
   //         recording step counts and wall-clock execution times with Stopwatch.

   // Step 4: Demonstrate how Ode45 step count quadruples every time N doubles,
   //         whereas Ode43s maintains nearly constant step counts across all grids.


Exercise 12: Cahn-Hilliard Fourth-Order Phase Separation via MOL
----------------------------------------------------------------

The 1D Cahn-Hilliard equation models spinodal decomposition of binary alloys:


.. math::

   \frac{\partial u}{\partial t} = \frac{\partial^2}{\partial x^2}\left(u^3 - u - \gamma \frac{\partial^2 u}{\partial x^2}\right), \qquad x \in [0, 1]


with periodic boundary conditions and :math:`\gamma = 10^{-3}`. Discretize on
:math:`N = 100` periodic nodes using fourth-order spatial differences, start
from small random fluctuations :math:`u(x, 0) = 0.05 \cos(6\pi x) + 0.02 \sin(14\pi x)`,
integrate over :math:`t \in [0, 0.05]` using ``Ode85s``, and verify exact mass
conservation :math:`\int_0^1 u(x, t)\,dx = \text{const}`.

Exercise 13: 1D Wave Equation via Second-Order MOL and Energy Conservation (Guided)
-----------------------------------------------------------------------------------

Solve the hyperbolic 1D vibrating string wave equation on :math:`x \in [0, 1]`
with fixed endpoints :math:`u(0, t) = u(1, t) = 0` and wave speed :math:`c = 1.0`:


.. math::

   \frac{\partial^2 u}{\partial t^2} = c^2 \frac{\partial^2 u}{\partial x^2}, \qquad
   u(x, 0) = \exp\left(-100(x - 0.5)^2\right), \qquad \frac{\partial u}{\partial t}(x, 0) = 0



.. code-block:: csharp

   // Step 1: Discretize N = 120 interior spatial nodes and form a 2N-state first-order
   //         system [u; v] where du/dt = v and dv/dt = c^2 * L * u.

   // Step 2: Integrate over two full wave reflection cycles t in [0, 2.0] using high-order
   //         non-stiff Ode78 with RelTol = 1e-10, AbsTol = 1e-12.

   // Step 3: Verify that the initial Gaussian pulse splits into two half-amplitude waves,
   //         inverts upon reflecting off the fixed boundaries, and recombines at t = 2.0.


Exercise 14: KdV Soliton Collision via Pseudospectral / Finite-Difference MOL
-----------------------------------------------------------------------------

Solve the nonlinear Korteweg-de Vries (KdV) equation on a periodic domain
:math:`x \in [-10, 10]`:


.. math::

   \frac{\partial u}{\partial t} + 6 u \frac{\partial u}{\partial x} + \frac{\partial^3 u}{\partial x^3} = 0


Initialize two right-moving solitons of speeds :math:`c_1 = 4.0` and :math:`c_2 = 1.5`
using :math:`u_k(x, 0) = \frac{c_k}{2} \text{sech}^2\left(\frac{\sqrt{c_k}}{2}(x - x_k)\right)`
placed at :math:`x_1 = -4` and :math:`x_2 = 1`. Discretize spatially on :math:`N = 200`
periodic grid points, integrate over :math:`t \in [0, 3.0]` using ``Ode67``,
and confirm that the faster soliton passes cleanly through the slower soliton
while preserving its amplitude and shape.

Exercise 15: 2D Steady-State Laplace Equation with Mixed Boundary Conditions (Guided)
-------------------------------------------------------------------------------------

Solve the 2D steady-state Laplace equation :math:`\nabla^2 T = \frac{\partial^2 T}{\partial x^2} + \frac{\partial^2 T}{\partial y^2} = 0`
on the unit square :math:`[0, 1]^2` with top edge held at :math:`T(x, 1) = \sin(\pi x)`
and homogeneous Dirichlet conditions :math:`T = 0` on the bottom, left, and right edges.


.. code-block:: csharp

   // Step 1: Build a 50 x 50 interior finite-difference grid (N = 2500 unknowns) with
   //         spacing h = 1.0 / 51.

   // Step 2: Assemble the 2500 x 2500 5-point discrete Laplacian SparseMatrix A and
   //         incorporate the top boundary condition sin(pi * x_i) / h^2 into RHS vector b.

   // Step 3: Solve A * T = b using SepalSolver's sparse linear solver (Mldivide) and
   //         reshape T into a 50 x 50 matrix.

   // Step 4: Compare against the exact analytical solution T_exact(x, y) =
   //         sin(pi * x) * sinh(pi * y) / sinh(pi) and plot the 2D heatmap/contour.


Exercise 16: 2D Steady-State Navier-Stokes Lid-Driven Cavity (Streamfunction-Vorticity)
---------------------------------------------------------------------------------------

Compute the steady-state incompressible viscous flow inside a 2D square cavity
:math:`[0, 1]^2` whose top lid moves right at unit speed :math:`u(x, 1) = 1`
at Reynolds number :math:`Re = 100`. Formulate the coupled nonlinear system
for streamfunction :math:`\psi` (:math:`\nabla^2 \psi = -\omega`) and vorticity
:math:`\omega` (:math:`\frac{1}{Re}\nabla^2 \omega = u \omega_x + v \omega_y`)
on a :math:`31 \times 31` grid with Thom's wall vorticity boundary conditions,
solve via ``Fsolve`` (with sparse Jacobian pattern) or pseudo-transient MOL
with ``Ode43s``, and plot the primary central vortex streamlines.

Exercise 17: 2D Transient Heat Diffusion on a Plate via Sparse MOL (Guided)
---------------------------------------------------------------------------

Simulate 2D transient heat conduction :math:`\frac{\partial T}{\partial t} = \alpha \left(\frac{\partial^2 T}{\partial x^2} + \frac{\partial^2 T}{\partial y^2}\right)`
(:math:`\alpha = 0.05`) on :math:`[0, 1]^2` starting from two hot circular spots
with insulated (Neumann) boundaries on all four sides.


.. code-block:: csharp

   // Step 1: Build a 40 x 40 grid (1600 nodes) and construct the 2D Neumann Laplacian
   //         SparseMatrix L using Kronecker products Kron(I, L1D) + Kron(L1D, I).

   // Step 2: Initialize T(x, y, 0) = 100*exp(-80*((x-0.3)^2 + (y-0.3)^2))
   //         + 80*exp(-80*((x-0.7)^2 + (y-0.7)^2)).

   // Step 3: Integrate over t in [0, 2.0] using Ode43s (passing L as the constant
   //         sparse Jacobian) and verify that total thermal energy remains conserved.


Exercise 18: 2D Gray-Scott Reaction-Diffusion Turing Spots
----------------------------------------------------------

Simulate the 2D Gray-Scott chemical reaction-diffusion system on :math:`[0, 2.5]^2`
with periodic boundaries on a :math:`64 \times 64` grid (:math:`4096` nodes per species):


.. math::

   \frac{\partial u}{\partial t} = D_u \nabla^2 u - u v^2 + F(1 - u), \qquad
   \frac{\partial v}{\partial t} = D_v \nabla^2 v + u v^2 - (F + k) v


Using :math:`D_u = 2 \times 10^{-5}`, :math:`D_v = 10^{-5}`, feed rate :math:`F = 0.037`,
and kill rate :math:`k = 0.06`, perturb a central square patch with
:math:`(u, v) = (0.5, 0.25)`, integrate over :math:`t \in [0, 4000]` via MOL
with ``Ode45`` or ``Ode43s``, and visualize the resulting self-replicating spots.

Exercise 19: Animated 2D Circular Membrane Vibration (Drumhead Modes) (Guided)
------------------------------------------------------------------------------

Solve and animate the 2D wave equation :math:`\frac{\partial^2 u}{\partial t^2} = c^2 \left(\frac{\partial^2 u}{\partial x^2} + \frac{\partial^2 u}{\partial y^2}\right)`
on :math:`[-1, 1]^2` with clamped edges :math:`u = 0` using ``Ode45`` and
``PlotLib`` frame updates.


.. code-block:: csharp

   // Step 1: Assemble the 2D Dirichlet Laplacian SparseMatrix L on a 45 x 45 interior
   //         grid and set wave speed c = 1.0.

   // Step 2: Initialize an off-center Gaussian displacement u(x, y, 0) =
   //         exp(-25 * ((x - 0.25)^2 + (y + 0.15)^2)) with zero initial velocity.

   // Step 3: Integrate over t in [0, 4.0] using Ode45 and resample onto 30 FPS frames.

   // Step 4: Loop through the frames and render animated 2D heatmap / contour snapshots
   //         showing circular wave ripples reflecting off the square boundary.


Exercise 20: 2D Single-Phase Compressible Reservoir Pressure Transient
----------------------------------------------------------------------

Model transient pressure drawdown :math:`p(x, y, t)` in a rectangular 2D oil
reservoir of dimensions :math:`L_x = 1000\text{ m}`, :math:`L_y = 600\text{ m}`
governed by the 2D diffusivity equation with a central producing well sink
:math:`q_w(t)`:


.. math::

   \phi c_t \frac{\partial p}{\partial t} = \frac{k}{\mu} \left(\frac{\partial^2 p}{\partial x^2} + \frac{\partial^2 p}{\partial y^2}\right) - q_w \delta(x - x_w, y - y_w)


With porosity :math:`\phi = 0.2`, total compressibility :math:`c_t = 1.5 \times 10^{-9}\text{ Pa}^{-1}`,
permeability :math:`k = 50\text{ mD}`, viscosity :math:`\mu = 2\text{ cP}`,
initial uniform pressure :math:`p_0 = 25\text{ MPa}`, and no-flow outer reservoir
boundaries, discretize on a :math:`41 \times 25` grid, integrate over 30 days
using ``Ode43s``, and plot the transient pressure cone of depression and wellblock
pressure decline curve.


Exercises: Partial Differential Equations
=========================================

These 20 exercises test your mastery of solving 1D parabolic and elliptic PDEs
via ``Pdepe``, coupled PDE-ODE systems, Method of Lines (MOL) spatial
discretization paired with SepalSolver ODE/DAE engines (``Ode45``, ``Ode43s``,
``Ode85s``, ``Ode43a``), finite-difference and spectral discretizations for 2D
steady-state and transient PDEs, and animated wave and diffusion visualizations
covered in Chapter 11.

Exercise 1: 1D Transient Heat Equation in Slab, Cylindrical, and Spherical Coordinates (Guided)
-----------------------------------------------------------------------------------------------

Solve the 1D transient heat conduction equation across planar (:math:`m = 0`),
cylindrical (:math:`m = 1`), and spherical (:math:`m = 2`) geometries using
SepalSolver's ``Pdepe`` solver:


.. math::

   \frac{\partial u}{\partial t} = \frac{1}{x^m} \frac{\partial}{\partial x}\left(x^m \frac{\partial u}{\partial x}\right), \qquad x \in [0, 1], \qquad t \in [0, 0.5]


subject to initial condition :math:`u(x, 0) = 1`, symmetry at :math:`x = 0`
(:math:`\frac{\partial u}{\partial x}(0, t) = 0`), and Dirichlet cooling
:math:`u(1, t) = 0`.


.. code-block:: csharp

   // Step 1: Build a spatial mesh 'xMesh' of 51 points on [0, 1] and a time output
   //         grid 'tSpan' of 25 points on [0, 0.5].

   // Step 2: Define the PDE coefficient delegate returning (c = 1, f = dudx, s = 0),
   //         initial condition ic(x) = 1.0, and boundary condition delegate enforcing
   //         zero flux at x = 0 and u = 0 at x = 1.

   // Step 3: Call Pdepe for symmetry parameter m = 0, m = 1, and m = 2.

   // Step 4: Plot the center temperature u(0, t) vs. t for all three geometries on
   //         one figure and observe faster cooling as m increases from 0 to 2.


Exercise 2: Analytical Fourier Series Verification of 1D Heat Diffusion
-----------------------------------------------------------------------

Solve the 1D heat equation :math:`u_t = \alpha u_{xx}` (:math:`\alpha = 0.25`)
on :math:`x \in [0, 1]` with initial temperature :math:`u(x, 0) = \sin(\pi x) + 0.5\sin(3\pi x)`
and homogeneous Dirichlet boundaries :math:`u(0, t) = u(1, t) = 0` over
:math:`t \in [0, 0.5]` using ``Pdepe``. Compare the numerical solution at
:math:`t = 0.2` and :math:`t = 0.5` against the exact analytical series
:math:`u_{\text{exact}}(x, t) = e^{-\alpha \pi^2 t}\sin(\pi x) + 0.5 e^{-9\alpha \pi^2 t}\sin(3\pi x)`
and report the maximum nodal error.

Exercise 3: Robin (Convective) Boundary Condition in Cooling Fin (Guided)
-------------------------------------------------------------------------

Model transient cooling of a 1D rod (:math:`x \in [0, 1]`) initially at
:math:`u(x, 0) = 100^\circ\text{C}`, insulated at :math:`x = 0`
(:math:`u_x(0, t) = 0`), and losing heat by Newton convection at :math:`x = 1`
into ambient fluid at :math:`u_\infty = 20^\circ\text{C}`:


.. math::

   -k \frac{\partial u}{\partial x}(1, t) = h \left(u(1, t) - u_\infty\right)



.. code-block:: csharp

   // Step 1: Set thermal conductivity k = 1.0, heat transfer coefficient h = 5.0,
   //         and ambient temperature u_inf = 20.0.

   // Step 2: Encode the right boundary condition in Pdepe's standard form
   //         p_R(x, t, u) + q_R(x, t) * f(x, t, u, dudx) = 0, where f = k * dudx,
   //         p_R = h * (u - u_inf), and q_R = 1.0.

   // Step 3: Solve on x in [0, 1], t in [0, 1.5] using Pdepe(0, ...) and plot spatial
   //         temperature profiles at t = 0.05, 0.2, 0.6, and 1.5.


Exercise 4: Advection-Diffusion Transport and Péclet Number Effects
-------------------------------------------------------------------

Solve the 1D contaminant advection-diffusion equation on :math:`x \in [0, 1]`:


.. math::

   \frac{\partial C}{\partial t} = D \frac{\partial^2 C}{\partial x^2} - v \frac{\partial C}{\partial x}, \qquad C(x, 0) = e^{-100(x - 0.2)^2}


with :math:`C(0, t) = 0`, :math:`\frac{\partial C}{\partial x}(1, t) = 0`,
advection velocity :math:`v = 1.0`, and diffusivity :math:`D \in \{0.05, 0.005\}`
over :math:`t \in [0, 0.6]` using ``Pdepe`` on a fine mesh of 151 nodes. Compare
diffusion-dominated (:math:`Pe = 20`) versus advection-dominated (:math:`Pe = 200`)
plume propagation.

Exercise 5: Nonlinear Burgers' Equation and Shock Steepening (Guided)
---------------------------------------------------------------------

Solve the viscous Burgers' equation, which combines nonlinear convective
steepening with viscous diffusion:


.. math::

   \frac{\partial u}{\partial t} + u \frac{\partial u}{\partial x} = \nu \frac{\partial^2 u}{\partial x^2}, \qquad x \in [0, 1], \qquad t \in [0, 0.5]



.. code-block:: csharp

   // Step 1: Set kinematic viscosity nu = 0.01 and initial condition u(x, 0) = sin(2 * pi * x)
   //         with homogeneous Dirichlet conditions u(0, t) = u(1, t) = 0.

   // Step 2: Express Burgers' equation in flux form du/dt = d/dx(nu * dudx - 0.5 * u^2)
   //         so Pdepe's flux term is f = nu * dudx - 0.5 * u * u and source s = 0.

   // Step 3: Solve on a 121-point spatial mesh using Pdepe and plot the wave steepening
   //         into an N-wave shock layer near x = 0.5.


Exercise 6: Fisher-KPP Reaction-Diffusion Traveling Wave
--------------------------------------------------------

The Fisher-Kolmogorov-Petrovsky-Piskunov (Fisher-KPP) equation models gene
propagation and combustion fronts:


.. math::

   \frac{\partial u}{\partial t} = D \frac{\partial^2 u}{\partial x^2} + r u (1 - u), \qquad x \in [0, 20], \qquad t \in [0, 15]


With :math:`D = 0.2`, :math:`r = 1.0`, initial localized pulse
:math:`u(x, 0) = \text{sech}^2(x - 2)`, and zero-flux Neumann boundary conditions
at :math:`x = 0` and :math:`x = 20`, integrate with ``Pdepe`` and verify that
the invading front approaches the theoretical minimal wave speed
:math:`c_{\min} = 2\sqrt{Dr} \approx 0.8944`.

Exercise 7: Coupled Two-Component Brusselator Reaction-Diffusion System (Guided)
--------------------------------------------------------------------------------

Use ``Pdepe`` with a 2-component vector state :math:`\mathbf{u} = [u_1, u_2]^T`
to simulate spatial Turing pattern formation in the 1D Brusselator PDE system:


.. math::

   \begin{aligned}
   \frac{\partial u_1}{\partial t} &= D_1 \frac{\partial^2 u_1}{\partial x^2} + A - (B + 1)u_1 + u_1^2 u_2 \\
   \frac{\partial u_2}{\partial t} &= D_2 \frac{\partial^2 u_2}{\partial x^2} + B u_1 - u_1^2 u_2
   \end{aligned}



.. code-block:: csharp

   // Step 1: Set A = 1.0, B = 3.0, D1 = 0.02, D2 = 0.1 on x in [0, 1], t in [0, 10]
   //         with homogeneous Neumann (no-flux) boundaries at x = 0 and x = 1.

   // Step 2: Set initial conditions u1(x, 0) = 1.0 + 0.1 * sin(2 * pi * x) and
   //         u2(x, 0) = 3.0 + 0.1 * cos(2 * pi * x).

   // Step 3: Solve the coupled 2-equation system via Pdepe and plot spatial profiles
   //         of u1(x, 10) and u2(x, 10).


Exercise 8: Buckley-Leverett Two-Phase Reservoir Waterflooding
--------------------------------------------------------------

In petroleum reservoir engineering, immiscible displacement of oil by water
in a 1D core (:math:`x \in [0, 1]`) obeys the nonlinear conservation law
regularized by small capillary dispersion :math:`\varepsilon = 0.005`:


.. math::

   \phi \frac{\partial S_w}{\partial t} + u_T \frac{\partial f_w(S_w)}{\partial x} = \varepsilon \frac{\partial^2 S_w}{\partial x^2}, \qquad
   f_w(S_w) = \frac{S_w^2}{S_w^2 + \frac{\mu_w}{\mu_o}(1 - S_w)^2}


With porosity :math:`\phi = 0.25`, total Darcy velocity :math:`u_T = 0.1`,
viscosity ratio :math:`\mu_w / \mu_o = 0.25`, initial connate saturation
:math:`S_w(x, 0) = 0.1`, injection condition :math:`S_w(0, t) = 0.9`, and
:math:`\frac{\partial S_w}{\partial x}(1, t) = 0`, solve on :math:`t \in [0, 1.5]`
using ``Pdepe`` and plot the advancing Buckley-Leverett shock front.

Exercise 9: Coupled PDE-ODE System — Reactor Wall Heat Exchange (Guided)
------------------------------------------------------------------------

Solve a coupled PDE-ODE problem where a 1D fluid temperature field
:math:`T(x, t)` exchanges heat with a lumped-capacitance solid reactor vessel
whose uniform temperature :math:`T_w(t)` evolves according to an ODE:


.. math::

   \begin{aligned}
   \frac{\partial T}{\partial t} &= \alpha \frac{\partial^2 T}{\partial x^2} - \beta (T - T_w(t)), \qquad x \in [0, 1] \\
   \frac{dT_w}{dt} &= \gamma \int_{0}^{1} (T(x, t) - T_w(t))\,dx
   \end{aligned}



.. code-block:: csharp

   // Step 1: Discretize T(x, t) on N = 51 spatial grid points x_i using second-order
   //         central finite differences with insulated boundaries T_x(0,t) = T_x(1,t) = 0.

   // Step 2: Append T_w(t) as the (N + 1)-th state variable in a unified state vector
   //         Y = [T_0, T_1, ..., T_{N-1}, T_w]^T and evaluate the spatial integral via Trapz.

   // Step 3: Set alpha = 0.05, beta = 2.0, gamma = 1.5, T(x, 0) = 100 * cos(pi * x)^2,
   //         T_w(0) = 20.0, and integrate over t in [0, 5] using Ode43s.

   // Step 4: Verify global thermal energy conservation and plot T_w(t) alongside T(0.5, t).


Exercise 10: Coupled PDE-ODE — Moving Boundary Stefan Melting Front
-------------------------------------------------------------------

Model 1D melting of a semi-infinite phase-change slab initially at its melting
temperature :math:`T_m = 0^\circ\text{C}` with surface boundary :math:`T(0, t) = T_s = 10^\circ\text{C}`.
The liquid phase occupies :math:`0 \le x \le s(t)`, where the melt front
position :math:`s(t)` obeys the Stefan ODE :math:`\frac{ds}{dt} = -\text{Ste}\,\frac{\partial T}{\partial x}(s(t), t)`.
Transform to the fixed coordinate :math:`\xi = x / s(t) \in [0, 1]`, solve
the coupled PDE-ODE system via Method of Lines with ``Ode45`` from
:math:`s(0) = 0.05`, and verify the exact Neumann similarity law :math:`s(t) \propto \sqrt{t}`.

Exercise 11: Method of Lines (MOL) — Stiffness Scaling with Mesh Refinement (Guided)
------------------------------------------------------------------------------------

Discretize the 1D heat equation :math:`u_t = u_{xx}` on :math:`x \in [0, 1]`
with :math:`u(0, t) = u(1, t) = 0` and :math:`u(x, 0) = \sin(\pi x)` via
central finite differences on :math:`N` interior points, producing an ODE system
:math:`\dot{\mathbf{u}} = A \mathbf{u}` whose stiffness ratio scales as
:math:`\mathcal{O}(N^2)`.


.. code-block:: csharp

   // Step 1: Loop over grid resolutions N in { 20, 50, 100 } with spacing h = 1.0 / (N + 1).

   // Step 2: Assemble the N x N tridiagonal Laplacian SparseMatrix A with -2/h^2 on the
   //         main diagonal and 1/h^2 on the first sub- and super-diagonals.

   // Step 3: Integrate on [0, 0.2] using both explicit Ode45 and stiff Ode43s,
   //         recording step counts and wall-clock execution times with Stopwatch.

   // Step 4: Demonstrate how Ode45 step count quadruples every time N doubles,
   //         whereas Ode43s maintains nearly constant step counts across all grids.


Exercise 12: Cahn-Hilliard Fourth-Order Phase Separation via MOL
----------------------------------------------------------------

The 1D Cahn-Hilliard equation models spinodal decomposition of binary alloys:


.. math::

   \frac{\partial u}{\partial t} = \frac{\partial^2}{\partial x^2}\left(u^3 - u - \gamma \frac{\partial^2 u}{\partial x^2}\right), \qquad x \in [0, 1]


with periodic boundary conditions and :math:`\gamma = 10^{-3}`. Discretize on
:math:`N = 100` periodic nodes using fourth-order spatial differences, start
from small random fluctuations :math:`u(x, 0) = 0.05 \cos(6\pi x) + 0.02 \sin(14\pi x)`,
integrate over :math:`t \in [0, 0.05]` using ``Ode85s``, and verify exact mass
conservation :math:`\int_0^1 u(x, t)\,dx = \text{const}`.

Exercise 13: 1D Wave Equation via Second-Order MOL and Energy Conservation (Guided)
-----------------------------------------------------------------------------------

Solve the hyperbolic 1D vibrating string wave equation on :math:`x \in [0, 1]`
with fixed endpoints :math:`u(0, t) = u(1, t) = 0` and wave speed :math:`c = 1.0`:


.. math::

   \frac{\partial^2 u}{\partial t^2} = c^2 \frac{\partial^2 u}{\partial x^2}, \qquad
   u(x, 0) = \exp\left(-100(x - 0.5)^2\right), \qquad \frac{\partial u}{\partial t}(x, 0) = 0



.. code-block:: csharp

   // Step 1: Discretize N = 120 interior spatial nodes and form a 2N-state first-order
   //         system [u; v] where du/dt = v and dv/dt = c^2 * L * u.

   // Step 2: Integrate over two full wave reflection cycles t in [0, 2.0] using high-order
   //         non-stiff Ode78 with RelTol = 1e-10, AbsTol = 1e-12.

   // Step 3: Verify that the initial Gaussian pulse splits into two half-amplitude waves,
   //         inverts upon reflecting off the fixed boundaries, and recombines at t = 2.0.


Exercise 14: KdV Soliton Collision via Pseudospectral / Finite-Difference MOL
-----------------------------------------------------------------------------

Solve the nonlinear Korteweg-de Vries (KdV) equation on a periodic domain
:math:`x \in [-10, 10]`:


.. math::

   \frac{\partial u}{\partial t} + 6 u \frac{\partial u}{\partial x} + \frac{\partial^3 u}{\partial x^3} = 0


Initialize two right-moving solitons of speeds :math:`c_1 = 4.0` and :math:`c_2 = 1.5`
using :math:`u_k(x, 0) = \frac{c_k}{2} \text{sech}^2\left(\frac{\sqrt{c_k}}{2}(x - x_k)\right)`
placed at :math:`x_1 = -4` and :math:`x_2 = 1`. Discretize spatially on :math:`N = 200`
periodic grid points, integrate over :math:`t \in [0, 3.0]` using ``Ode67``,
and confirm that the faster soliton passes cleanly through the slower soliton
while preserving its amplitude and shape.

Exercise 15: 2D Steady-State Laplace Equation with Mixed Boundary Conditions (Guided)
-------------------------------------------------------------------------------------

Solve the 2D steady-state Laplace equation :math:`\nabla^2 T = \frac{\partial^2 T}{\partial x^2} + \frac{\partial^2 T}{\partial y^2} = 0`
on the unit square :math:`[0, 1]^2` with top edge held at :math:`T(x, 1) = \sin(\pi x)`
and homogeneous Dirichlet conditions :math:`T = 0` on the bottom, left, and right edges.


.. code-block:: csharp

   // Step 1: Build a 50 x 50 interior finite-difference grid (N = 2500 unknowns) with
   //         spacing h = 1.0 / 51.

   // Step 2: Assemble the 2500 x 2500 5-point discrete Laplacian SparseMatrix A and
   //         incorporate the top boundary condition sin(pi * x_i) / h^2 into RHS vector b.

   // Step 3: Solve A * T = b using SepalSolver's sparse linear solver (Mldivide) and
   //         reshape T into a 50 x 50 matrix.

   // Step 4: Compare against the exact analytical solution T_exact(x, y) =
   //         sin(pi * x) * sinh(pi * y) / sinh(pi) and plot the 2D heatmap/contour.


Exercise 16: 2D Steady-State Navier-Stokes Lid-Driven Cavity (Streamfunction-Vorticity)
---------------------------------------------------------------------------------------

Compute the steady-state incompressible viscous flow inside a 2D square cavity
:math:`[0, 1]^2` whose top lid moves right at unit speed :math:`u(x, 1) = 1`
at Reynolds number :math:`Re = 100`. Formulate the coupled nonlinear system
for streamfunction :math:`\psi` (:math:`\nabla^2 \psi = -\omega`) and vorticity
:math:`\omega` (:math:`\frac{1}{Re}\nabla^2 \omega = u \omega_x + v \omega_y`)
on a :math:`31 \times 31` grid with Thom's wall vorticity boundary conditions,
solve via ``Fsolve`` (with sparse Jacobian pattern) or pseudo-transient MOL
with ``Ode43s``, and plot the primary central vortex streamlines.

Exercise 17: 2D Transient Heat Diffusion on a Plate via Sparse MOL (Guided)
---------------------------------------------------------------------------

Simulate 2D transient heat conduction :math:`\frac{\partial T}{\partial t} = \alpha \left(\frac{\partial^2 T}{\partial x^2} + \frac{\partial^2 T}{\partial y^2}\right)`
(:math:`\alpha = 0.05`) on :math:`[0, 1]^2` starting from two hot circular spots
with insulated (Neumann) boundaries on all four sides.


.. code-block:: csharp

   // Step 1: Build a 40 x 40 grid (1600 nodes) and construct the 2D Neumann Laplacian
   //         SparseMatrix L using Kronecker products Kron(I, L1D) + Kron(L1D, I).

   // Step 2: Initialize T(x, y, 0) = 100*exp(-80*((x-0.3)^2 + (y-0.3)^2))
   //         + 80*exp(-80*((x-0.7)^2 + (y-0.7)^2)).

   // Step 3: Integrate over t in [0, 2.0] using Ode43s (passing L as the constant
   //         sparse Jacobian) and verify that total thermal energy remains conserved.


Exercise 18: 2D Gray-Scott Reaction-Diffusion Turing Spots
----------------------------------------------------------

Simulate the 2D Gray-Scott chemical reaction-diffusion system on :math:`[0, 2.5]^2`
with periodic boundaries on a :math:`64 \times 64` grid (:math:`4096` nodes per species):


.. math::

   \frac{\partial u}{\partial t} = D_u \nabla^2 u - u v^2 + F(1 - u), \qquad
   \frac{\partial v}{\partial t} = D_v \nabla^2 v + u v^2 - (F + k) v


Using :math:`D_u = 2 \times 10^{-5}`, :math:`D_v = 10^{-5}`, feed rate :math:`F = 0.037`,
and kill rate :math:`k = 0.06`, perturb a central square patch with
:math:`(u, v) = (0.5, 0.25)`, integrate over :math:`t \in [0, 4000]` via MOL
with ``Ode45`` or ``Ode43s``, and visualize the resulting self-replicating spots.

Exercise 19: Animated 2D Circular Membrane Vibration (Drumhead Modes) (Guided)
------------------------------------------------------------------------------

Solve and animate the 2D wave equation :math:`\frac{\partial^2 u}{\partial t^2} = c^2 \left(\frac{\partial^2 u}{\partial x^2} + \frac{\partial^2 u}{\partial y^2}\right)`
on :math:`[-1, 1]^2` with clamped edges :math:`u = 0` using ``Ode45`` and
``PlotLib`` frame updates.


.. code-block:: csharp

   // Step 1: Assemble the 2D Dirichlet Laplacian SparseMatrix L on a 45 x 45 interior
   //         grid and set wave speed c = 1.0.

   // Step 2: Initialize an off-center Gaussian displacement u(x, y, 0) =
   //         exp(-25 * ((x - 0.25)^2 + (y + 0.15)^2)) with zero initial velocity.

   // Step 3: Integrate over t in [0, 4.0] using Ode45 and resample onto 30 FPS frames.

   // Step 4: Loop through the frames and render animated 2D heatmap / contour snapshots
   //         showing circular wave ripples reflecting off the square boundary.


Exercise 20: 2D Single-Phase Compressible Reservoir Pressure Transient
----------------------------------------------------------------------

Model transient pressure drawdown :math:`p(x, y, t)` in a rectangular 2D oil
reservoir of dimensions :math:`L_x = 1000\text{ m}`, :math:`L_y = 600\text{ m}`
governed by the 2D diffusivity equation with a central producing well sink
:math:`q_w(t)`:


.. math::

   \phi c_t \frac{\partial p}{\partial t} = \frac{k}{\mu} \left(\frac{\partial^2 p}{\partial x^2} + \frac{\partial^2 p}{\partial y^2}\right) - q_w \delta(x - x_w, y - y_w)


With porosity :math:`\phi = 0.2`, total compressibility :math:`c_t = 1.5 \times 10^{-9}\text{ Pa}^{-1}`,
permeability :math:`k = 50\text{ mD}`, viscosity :math:`\mu = 2\text{ cP}`,
initial uniform pressure :math:`p_0 = 25\text{ MPa}`, and no-flow outer reservoir
boundaries, discretize on a :math:`41 \times 25` grid, integrate over 30 days
using ``Ode43s``, and plot the transient pressure cone of depression and wellblock
pressure decline curve.

