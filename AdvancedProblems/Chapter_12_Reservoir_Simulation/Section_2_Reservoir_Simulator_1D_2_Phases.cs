

using ScottPlot.PlotStyles;

namespace ConsoleApp1.TrainingFiles.Chapter_12_Reservoir_Simulation
{
    internal class Section_2_Reservoir_Simulator_1D_2_Phases
    {
        public static void Run()
        {
            /// <BookContent>
            /// <header 2> Technical Overview and Mathematical Framework </header 2>
            /// In this section, we develop a comprehensive, fully implicit 1D two-phase reservoir simulator that models the transient, coupled flow of immiscible oil and water through a heterogeneous porous medium. The simulator is designed to capture the complex fluid-fluid and fluid-rock interactions that occur during waterflooding performance.
            /// 
            /// The mathematical framework couples the physics of multiphase porous media flow with operational engineering constraints.It incorporates highly nonlinear constitutive relationships—including fluid compressibilities, pressure-dependent viscosities, relative permeability curves, and capillary pressure effects—along with dynamic well control logic and an automated adaptive time-stepping engine.
            /// 
            /// <header 3> Governing Flow Equations </header 3>
            /// The core of the simulator is governed by mass conservation equations for each fluid phase: water (:math:`w`) and oil (:math:`o`). In a 1D horizontal system, assuming Darcy flow, the partial differential equations(PDEs) are expressed as:
            /// Water Phase Mass Conservation:
            /// <math>
            /// \frac{\partial }{\partial x} \left[ \alpha \frac{k \cdot k_ { rw }}{\mu_w B_w} \frac{\partial P_w}{\partial x} \right] \pm q_w = \frac{1}{\beta} \frac{\partial}{\partial t} \left( \frac{\phi S_w}{ B_w} \right)
            /// </math>
            /// 
            /// Oil Phase Mass Conservation:
            /// <math>
            /// \frac{\partial}{\partial x} \left[ \alpha \frac{ k \cdot k_{ ro} }{\mu_o B_o} \frac{\partial P_o} {\partial x} \right] \pm q_o = \frac{ 1} {\beta} \frac{\partial} {\partial t} \left( \frac{\phi S_o} { B_o} \right)
            /// </math>
            /// 
            /// Where:
            /// :math:`P_o` and :math:`P_w` are the oil and water phase pressures respectively (:math:`\text{psi}`).
            /// 
            /// :math:`S_o` and :math:`S_w` are the oil and water phase saturations, satisfying the algebraic constraint: :math:`S_o + S_w = 1.0`.
            /// 
            /// :math:`k` is the absolute rock permeability(:math:`\text{md}`), and :math:`\phi` is the rock porosity.
            /// 
            /// :math:`\alpha` (:math:`1.127 \times 10^{ -3}`) and :math:`\beta` (:math:`5.615\ \text{ ft}^3/\text{bbl}`) are conversion constants matching standard field units.
            /// 
            /// :math:`q_w, q_o` represent volumetric source/sink well terms (:math:`\text{STB/day}`).
            /// 
            /// Constitutive and Petrophysical Relationships
            /// 
            /// To close the system of equations, several empirical and thermodynamic relationships are explicitly modeled as functions of the primary state variables (:math:`P_o` and :math:`S_w`):
            /// 
            /// Phase Pressure Coupling (Capillary Pressure)
            /// The water phase pressure is dynamically linked to the oil phase pressure via the laboratory-measured imbibition capillary pressure function (:math:`P_{ cI}`):
            /// <math>
            /// P_w = P_o - P_{ cI} (S_w)
            /// </math>
            /// 
            /// The capillary pressure curve is scaled using an effective saturation profile(:math:`S_{ we}`):
            /// <math>
            /// S_{ we} = \frac{ S_w - S_{ wr} }  { 1 - S_{ wr} -S_{ or} }
            /// </math>
            /// 
            /// <math>
            /// P_{ cI}(S_w) = P_e \cdot \left[ (S_{we})^{ -0.5}-1 \right]
            /// </math>
            /// 
            /// where :math:`P_e` is the entry capillary pressure, :math:`S_{ wr}` is the residual water saturation, and :math:`S_{ or}` is the residual oil saturation.
            /// 
            /// Relative Permeability(Modified Corey-Brooks Model)
            /// Multiphase fluid interference inside the pore throat structure is dictated by power-law relative permeability functions:
            /// 
            /// <math>
            /// k_{ rw}(S_w) = k_{ rw0} \cdot(S_{ we})^{ n_w}
            /// </math>
            /// 
            /// <math>
            /// k_{ ro}(S_o) = k_{ ro0} \cdot \left(1 - \frac{(1 - S_o) - S_{wr}}{ 1 - S_{ wr} -S_{ or} }\right)^{n_o}
            /// </math>
            /// 
            /// Fluid PVT Behavior (Compressibility and Viscosity)
            /// Fluid volumes and flows scale dynamically with local pressure fields to model slightly compressible behaviors:
            /// 
            /// <math>
            /// B_o(P_o) = B_{ o0} \cdot e^{c_o(2000 - P_o)} \quad \text{and} \quad B_w(P_w) = B_{ w0} \cdot e^{c_w(2500 - P_w)}
            /// </math>
            /// 
            /// <math>
            /// \mu_o(P_o) = \mu_{o0} \cdot e^{b_o(P_o - 2000)} \quad \text{and} \quad \mu_w(P_w) = \mu_{w0} \cdot e^{b_w(P_w - 2500)}
            /// </math>
            /// 
            /// Spatial Discretization &Transmissibilities
            /// 
            /// The continuous governing equations are discretized in space using a block-centered finite volume formulation.For fluid flow between block :math:`i` and block :math:`i+1`, the inter-block absolute permeability is resolved using a harmonic mean:
            /// 
            /// <math>
            /// k_{i+1/2} = \text{Harmmean}(k_i, k_{i+1}) = \cfrac{2}{\cfrac{1}{k_i} + \cfrac{1}{k_{i+1}}}
            /// </math> 
            /// 
            /// To ensure numerical stability and avoid unphysical oscillations across displacement fronts, the phase fluid mobilities (:math:`k_{r}/(\mu B)`) are evaluated using Single-Point Upstream Weighting. The properties are chosen entirely from the cell possessing the higher phase pressure:
            /// 
            /// <math>
            /// \left(\cfrac{k_{rw}}{\mu_w B_w} \right)_{i+1/2} = \begin{cases} 
            ///     \left(\cfrac{k_{rw}}{\mu_w B_w} \right)_i & \text{if} P_{w, i} > P_{w,i+1} \\
            ///     \left(\cfrac{k_{rw}}{\mu_w B_w} \right)_{i+1} & \text{if} P_{w, i+1} > P_{ w,i} 
            /// \end{cases}
            /// </math>
            /// 
            /// 
            /// Wellbore Boundary Equations and Operational Controls
            /// Wells represent external localized source/sink boundary constraints modeled via a radial inflow Peaceman formulation. The equivalent well block radius (:math:`r_e`) and baseline Well Index (:math:`WI`) are evaluated as:

            /// <math>
            /// r_e = 0.14\sqrt{\Delta x^2 + \Delta y^2}
            /// </math>
            /// 
            /// <math>
            /// WI = \frac{2\pi \alpha \cdot k \cdot \Delta z}{\ln(r_e / r_w)}
            /// </math>
            /// 
            /// The individual phase flow rates produced or injected in a grid block are functions of the drawdown between the cell pressure and the wellbore's bottomhole flowing pressure (:math:`P_{wf}`):
            /// 
            /// <math>
            /// Q_w = WI \cdot \frac{k_{rw}}{\mu_w B_w} \cdot(P_{ wf} - P_w)
            /// </math>
            /// 
            /// <math>
            /// Q_o = WI \cdot \frac{k_{ro}}{\mu_o B_o} \cdot(P_{ wf} - P_o)
            /// </math>
            /// 
            /// Dynamic Constraint Swapping
            /// 
            /// Wells operate on dual-modifier switching scripts. They enforce target surface volume constraints as long as the system remains within safe pressure limits:
            /// 
            /// Producer: Operates at a target production rate :math:`Q_{ target}`. If the calculated :math:`P_{ wf}` drops below the mechanical limit :math:`P_{ min}` (:math:`1500\ \text{psi}`), the control loop automatically switches to variable-rate, fixed-BHP mode (:math:`P_{ wf} = P_{ min}`).

            /// Injector: Operates at a target injection rate :math:`Q_{ target}`. If the injection pressure exceeds a formation fracturing threshold :math:`P_{ max}` (:math:`4500\ \text{psi}`), the solver seamlessly overrides the control variables to fixed-pressure boundaries (:math:`P_{wf} = P_{max}`).
            /// 
            /// Numerical Solution and Post-Processing
            /// Applying backward Euler finite differences (Full_Implicit) in time yields a highly non-linear algebraic system of discrete residual equations at each time level (:math:`n+1`). The total mathematical system vector is assembled explicitly via a custom packing scheme:
            /// <math>
            ///     \vec{R}(\vec{x}) = \begin{bmatrix} \vec{R_{oil}} \\ \vec{R_{water}} \\ \vec{R_{wellbore-balance}} \\ \vec{R_{operational-controls}} \end{bmatrix} = \vec{0}
            /// </math>
            /// This combined system is solved iteratively using the high-performance Fsolve method, which is part of the Solver class inside SepalSolver—a proprietary scientific computing and mathematical library developed by CypherCrescent. To maximize computational throughput, the simulator pairs SepalSolver's root-finding capabilities with an automated adaptive time-stepping loop. If the non-linear solver encounters a convergence failure or an operational constraint violation, the engine automatically cuts the time step size (:math:`\Delta t`) by :math:`75\%` and retries the step. Conversely, when convergence is achieved rapidly (:math:`\text{Iterations} < 4`), the engine safely scales up :math:`\Delta t` by :math:`25\%` for subsequent steps.
            /// Finally, the localized state data histories collected are processed dynamically to output diagnostic performance graphs (tracking fractional water cuts, bottomhole pressures, and overall volumetric sweep efficiency) while compiling a high-speed animated GIF visualizing the propagation of the transient water saturation shock front over time.
            /// 
            /// 
            /// <code>
            {
                // =========================================================================
                // STAGE 1: GLOBAL SIMULATION PARAMETERS & FIELD CHARACTERISTICS
                // =========================================================================
                int Nblocks = 25, L = Nblocks - 1, M = 2 * Nblocks, Nwells = 2;

                double Pinit = 3000, Sinit = 0.2, Sw_r = 0.10, So_r = 0.15,
                       μw0 = 5.005, μo0 = 2, kro0 = 1.0, krw0 = 0.30, Pe = 2,
                       co = 2e-5, cw = 4e-6, cr = 1e-5, bo = 2e-5, bw = 4e-10,
                       Bw0 = 1.005, Bo0 = 1.4, no = 2.5, nw = 3;

                var Producer = (MinPressure: 1500.0, ProdRate: 0.0, OilRate: 0.0, WaterRate: 0.0, Index: 0);
                var Injector = (MaxPressure: 4500.0, InjRate: 0.0, OilRate: 0.0, WaterRate: 0.0, Index: 24);

                // =========================================================================
                // STAGE 2: DATA STRUCTURE PACKING & UNPACKING
                // =========================================================================
                (ColVec, ColVec, ColVec, ColVec) Unpack(ColVec x)
                {
                    int indx = 0;
                    ColVec Po = Zeros(Nblocks), Sw = Zeros(Nblocks),
                           Pwells = Zeros(Nwells), Qwells = Zeros(Nwells);

                    for (int i = 0; i < Nblocks; i++)
                    {
                        Po[i] = x[indx++];
                        Sw[i] = x[indx++];
                    }
                    for (int i = 0; i < Nwells; i++)
                    {
                        Pwells[i] = x[indx++];
                        Qwells[i] = x[indx++];
                    }
                    return (Po, Sw, Pwells, Qwells);
                }

                ColVec Pack(ColVec Ro, ColVec Rw, ColVec Rwells, ColVec Rcontrol)
                {
                    int indx = 0;
                    ColVec R_total = Zeros(M + 2 * Nwells);

                    for (int i = 0; i < Nblocks; i++)
                    {
                        R_total[indx++] = Ro[i];
                        R_total[indx++] = Rw[i];
                    }
                    for (int i = 0; i < Nwells; i++)
                    {
                        R_total[indx++] = Rwells[i];
                        R_total[indx++] = Rcontrol[i];
                    }
                    return R_total;
                }

                // =========================================================================
                // STAGE 3: CONSTITUTIVE EQUATIONS & PETROPHYSICAL RELATIONS
                // =========================================================================
                // Clamped normalized saturations prevent NaN from fractional powers during Newton steps
                double Sws(double Sw) => Clamp((Sw - Sw_r) / (1 - Sw_r), 1e-4, 1.0);
                double Swe(double Sw) => Clamp((Sw - Sw_r) / (1 - Sw_r - So_r), 1e-4, 1.0);

                double Pc_D(double Sw) => Pe * Pow(Sws(Sw), -0.5);
                double Pc_I(double Sw) => Pe * (Pow(Swe(Sw), -0.5) - 1);

                double Bo(double Po) => Bo0 * Exp(co * (1500 - Po));
                double Bw(double Pw) => Bw0 * Exp(cw * (2500 - Pw));

                double μo(double Po) => μo0 * Exp(bo * (Po - 1500));
                double μw(double Pw) => μw0 * Exp(bw * (Pw - 2500));

                double Krw(double Sw) => krw0 * Pow(Swe(Sw), nw);
                double Kro(double So) => kro0 * Pow(Clamp(1.0 - Swe(1.0 - So), 0.0, 1.0), no);

                double Harmmean(double x1, double x2) => 2.0 / (1.0 / x1 + 1.0 / x2);

                double alpha = 1.127e-3;
                double alpha_well = alpha * 2 * pi;
                double beta = 5.615;

                double dt, Dx = 200, Dy = 1000, Dz = 20, Ax = Dy * Dz,
                       V = Dx * Dy * Dz / beta, re = 510, rw = 0.5, WI, WIw, WIo;

                ColVec Phi = Randn(Nblocks, 0.2, 0.01);
                ColVec K = Randn(Nblocks, 900.0, 300.0);

                ColVec Po_n, Sw_n, Pwells_n, Qwells_n, Pw_n, So_n;
                bool[] RateControl = [true, true];

                // =========================================================================
                // STAGE 4: NONLINEAR RESIDUAL FORMULATION
                // =========================================================================
                ColVec Residual(ColVec xnp1)
                {
                    double Po_up, Pw_up, So_up, Sw_up, Tr, Tw, To;

                    var (Po_np1, Sw_np1, Pwells_np1, Qwells_np1) = Unpack(xnp1);

                    ColVec Pw_np1 = [.. Po_np1.Zip(Sw_np1, (po, sw) => po - Pc_I(sw))],
                             So_np1 = [.. Sw_np1.Select(sw => 1.0 - sw)];

                    ColVec Rw = Zeros(Nblocks), Ro = Zeros(Nblocks),
                             Rwells = Zeros(Nwells), Rcontrol = Zeros(Nwells);

                    for (int i = 0; i < Nblocks; i++)
                    {
                        if (i > 0)
                        {
                            Tr = alpha * Ax * Harmmean(K[i - 1], K[i]);

                            (Pw_up, Sw_up) = Pw_np1[i - 1] > Pw_np1[i] ?
                                (Pw_np1[i - 1], Sw_np1[i - 1]) : (Pw_np1[i], Sw_np1[i]);
                            Tw = Tr * Krw(Sw_up) / (μw(Pw_up) * Bw(Pw_up));
                            Rw[i] += Tw * (Pw_np1[i - 1] - Pw_np1[i]) / Dx;

                            (Po_up, So_up) = Po_np1[i - 1] > Po_np1[i] ?
                                (Po_np1[i - 1], So_np1[i - 1]) : (Po_np1[i], So_np1[i]);
                            To = Tr * Kro(So_up) / (μo(Po_up) * Bo(Po_up));
                            Ro[i] += To * (Po_np1[i - 1] - Po_np1[i]) / Dx;
                        }

                        if (i < L)
                        {
                            Tr = alpha * Ax * Harmmean(K[i], K[i + 1]);

                            (Pw_up, Sw_up) = Pw_np1[i + 1] > Pw_np1[i] ?
                                (Pw_np1[i + 1], Sw_np1[i + 1]) : (Pw_np1[i], Sw_np1[i]);
                            Tw = Tr * Krw(Sw_up) / (μw(Pw_up) * Bw(Pw_up));
                            Rw[i] += Tw * (Pw_np1[i + 1] - Pw_np1[i]) / Dx;

                            (Po_up, So_up) = Po_np1[i + 1] > Po_np1[i] ?
                                (Po_np1[i + 1], So_np1[i + 1]) : (Po_np1[i], So_np1[i]);
                            To = Tr * Kro(So_up) / (μo(Po_up) * Bo(Po_up));
                            Ro[i] += To * (Po_np1[i + 1] - Po_np1[i]) / Dx;
                        }

                        // Rock compressibility factor (1 + cr*(Po - Pinit)) included if desired; kept standard here
                        Rw[i] -= V * Phi[i] * (Sw_np1[i] / Bw(Pw_np1[i]) - Sw_n[i] / Bw(Pw_n[i])) / dt;
                        Ro[i] -= V * Phi[i] * (So_np1[i] / Bo(Po_np1[i]) - So_n[i] / Bo(Po_n[i])) / dt;
                    }

                    re = 0.14 * Hypot(Dx, Dy);
                    int idx;

                    // --- Producer ---
                    Rwells[0] += Qwells_np1[0];
                    idx = Producer.Index;
                    WI = alpha_well * K[idx] * Dz / Log(re / rw);
                    WIw = WI * Krw(Sw_np1[idx]) / (μw(Pw_np1[idx]) * Bw(Pw_np1[idx]));
                    WIo = WI * Kro(So_np1[idx]) / (μo(Po_np1[idx]) * Bo(Po_np1[idx]));

                    double prodQw = (Pwells_np1[0] - Pw_np1[idx]) * WIw;
                    double prodQo = (Pwells_np1[0] - Po_np1[idx]) * WIo;

                    Rw[idx] += prodQw;
                    Ro[idx] += prodQo;
                    Rwells[0] -= (prodQw + prodQo);
                    Rcontrol[0] = RateControl[0] ?
                        Qwells_np1[0] - Producer.ProdRate : Pwells_np1[0] - Producer.MinPressure;

                    // --- Injector ---
                    Rwells[1] += Qwells_np1[1];
                    idx = Injector.Index;
                    WI = alpha_well * K[idx] * Dz / Log(re / rw);
                    WIw = WI * krw0 / (μw(Pw_np1[idx]) * Bw(Pw_np1[idx]));

                    double injQw = (Pwells_np1[1] - Pw_np1[idx]) * WIw;

                    Rw[idx] += injQw;
                    Rwells[1] -= injQw;
                    Rcontrol[1] = RateControl[1] ?
                        Qwells_np1[1] - Injector.InjRate : Pwells_np1[1] - Injector.MaxPressure;

                    return Pack(Ro, Rw, Rwells, Rcontrol);
                }

                // Safe linear interpolation utilities (handles boundary clamping)
                double betweenab(double a, double b, double f) => a + f * (b - a);

                double interps(List<double> X, List<double> Y, double x)
                {
                    if (x <= X[0]) return Y[0];
                    if (x >= X[^1]) return Y[^1];
                    int i = X.FindIndex(xi => xi > x);
                    if (i <= 0) return Y[^1];
                    double f = (x - X[i - 1]) / (X[i] - X[i - 1]);
                    return betweenab(Y[i - 1], Y[i], f);
                }

                ColVec interpa(List<double> X, List<ColVec> Y, double x)
                {
                    if (x <= X[0]) return [.. Y[0]];
                    if (x >= X[^1]) return [.. Y[^1]];
                    int i = X.FindIndex(xi => xi > x);
                    if (i <= 0) return [.. Y[^1]];
                    double f = (x - X[i - 1]) / (X[i] - X[i - 1]);
                    return [.. Y[i - 1].Zip(Y[i], (a, b) => betweenab(a, b, f))];
                }

                string Write(ColVec data)
                {
                    var chunks = data.Chunk(8);
                    List<string> sb = [];
                    foreach (var chunk in chunks)
                        sb.Add(string.Join(", ", chunk.Select(x => x.ToString("F2"))));
                    return string.Join(", \n", sb);
                }

                // =========================================================================
                // STAGE 5: RUNTIME EXECUTION MANAGEMENT LOOP & SENSITIVITY DESIGN
                // =========================================================================
                double EndTime = 10000;
                double delt = EndTime / 300;

                for (int rate = 200; rate <= 500; rate += 100)
                {
                    dt = 0.01;
                    // FIX: Reset well control modes for each new sensitivity run
                    RateControl = [true, true];

                    Po_n = Repmat(Pinit, Nblocks); Sw_n = Repmat(Sinit, Nblocks);
                    Pwells_n = Repmat(Pinit, Nwells); Qwells_n = Zeros(Nwells);
                    Pw_n = [.. Po_n.Zip(Sw_n, (po, sw) => po - Pc_I(sw))];
                    So_n = [.. Sw_n.Select(sw => 1.0 - sw)];

                    List<ColVec> P = [Po_n], S = [Sw_n];
                    List<double> Time = [0.0], WaterCut = [0.0], SweepEff = [0.0],
                        ProdRate = [Qwells_n[0]], InjRate = [Qwells_n[1]],
                        ProdPwf = [Pwells_n[0]], InjPwf = [Pwells_n[1]];

                    Producer.ProdRate = -rate;
                    Injector.InjRate = rate;

                    Subplot(7, 4, [0, 1, 4, 5]);
                    var Pbhp = Plot([0], [0], "r", 2);
                    Axis([0, EndTime, 0, Injector.MaxPressure * 1.1]);
                    Title("Producer BHP");

                    Subplot(7, 4, [8, 9, 12, 13]);
                    var Prate = Plot([0], [0], "r", 2);
                    // FIX: Ymin < Ymax for negative production rates
                    Axis([0, EndTime, Producer.ProdRate * 1.1, 0]);
                    Title("Producer Rate");

                    Subplot(7, 4, [16, 17, 20, 21]);
                    var Pbsw = Plot([0], [0], "r", 2);
                    Axis([0, EndTime, 0, 105]);
                    Title("Producer WaterCut");

                    Subplot(7, 4, [2, 3, 6, 7]);
                    var Ibhp = Plot([0], [0], "b", 2);
                    Axis([0, EndTime, 0, Injector.MaxPressure * 1.1]);
                    Title("Injector BHP");

                    Subplot(7, 4, [10, 11, 14, 15]);
                    var Irate = Plot([0], [0], "b", 2);
                    Axis([0, EndTime, 0, Injector.InjRate * 1.1]);
                    Title("Injector Rate");

                    Subplot(7, 4, [18, 19, 22, 23]);
                    var Iswp = Plot([0], [0], "b", 2);
                    Axis([0, EndTime, 0, 105]);
                    Title("Injector Sweep Efficiency");

                    Subplot(7, 4, [24, 25, 26, 27]);
                    double[] xpf = [0.3, 0.7], ypf = Linspace(0.3, 0.7, 5);
                    var (xperf, yperf) = Meshgrid(xpf, ypf);
                    Rectangle([Producer.Index + 0.45, 0.2, 0.1, 1.6]); HoldOn();
                    Plot(Producer.Index + xperf, yperf, "k", 2);
                    Rectangle([Injector.Index + 0.45, 0.2, 0.1, 1.6]);
                    Plot(Injector.Index + xperf, yperf, "k", 2);
                    double[] xres = [0, 0, Nblocks, Nblocks], yres = [0, 1, 1, 0];
                    Fill(xres, yres, [1, 0, 0], 0.5);
                    xpf = Linspace(0.5, Nblocks - 0.5, Nblocks);
                    ypf = Repmat(Sinit, Nblocks + 2);
                    double[] xplot = [0, 0, .. xpf, Nblocks, Nblocks];
                    double[] yplot = [0, .. ypf, 0];
                    var Water = Fill(xplot, yplot, [0, 0, 1], 0.5, 0);
                    Axis([0, Nblocks, 0, 2.5]);
                    Title("Water Saturation Front");
                    HoldOff();

                    ColVec xs = Pack(Po_n, Sw_n, Pwells_n, Qwells_n), xn;
                    var opts = SolverSet(MaxIter: 15, AbsTol: 1e-6, UseParallel: true);

                    Console.WriteLine($"""
                    ======================================================================
                               Starting simulation for Rate = {rate} STB/day
                    Time: {0:F2} days | Producer BHP: {Pinit:F2} psi | Injector BHP: {Pinit:F2} psi
                    Pressure: 
                    {Write(Po_n)}
                    Saturation:
                    {Write(Sw_n)}
                    """);

                    // =========================================================================
                    // STAGE 6: CORE TIME-STEPPING INTERACTION LOOP
                    // =========================================================================
                    double[] displaytimes = Linspace(0, EndTime, 21);
                    double printtime = 0;

                    while (Time.Last() < EndTime)
                    {
                        // Clamp final step so we don't overshoot EndTime unnecessarily
                        if (Time.Last() + dt > EndTime)
                            dt = EndTime - Time.Last();

                        if (displaytimes.Any(t => (Time.Last() - t) * (Time.Last() + dt - t) <= 0 && t > Time.Last()))
                        {
                            opts.Display = true;
                            printtime = Array.Find(displaytimes,
                                t => (Time.Last() - t) * (Time.Last() + dt - t) <= 0 && t > Time.Last());
                        }
                        else
                        {
                            opts.Display = false;
                        }
                        if (opts.Display)
                            Console.WriteLine($"\nTime: {printtime:F2} days");

                        xn = [.. Fsolve(Residual, xs, opts)];

                        if (!opts.ans.IsConverged)
                        {
                            dt = 0.25 * dt;
                            if (dt < 1e-5) throw new Exception("Time step became too small (non-convergence).");
                            //Console.WriteLine($"Rejected (Non-Convergence) at time T = {Time.Last() + dt}-> Cutting dt");
                            continue;
                        }

                        var (Po_s, Sw_s, Pwells_s, Qwells_s) = Unpack(xn);

                        // Validate Producer constraints
                        if (RateControl[0] && Pwells_s[0] < Producer.MinPressure)
                        {
                            RateControl[0] = false;
                            Console.WriteLine("Rejected (Minimum Producer BHP Violated -> Switching to BHP Control)");
                            continue;
                        }

                        // Validate Injector constraints
                        if (RateControl[1] && Pwells_s[1] > Injector.MaxPressure)
                        {
                            RateControl[1] = false;
                            Console.WriteLine("Rejected (Maximum Injector BHP Violated -> Switching to BHP Control)");
                            continue;
                        }

                        // Accept state
                        (Po_n, Sw_n, Pwells_n, Qwells_n) = (Po_s, Sw_s, Pwells_s, Qwells_s);
                        Pw_n = [.. Po_n.Zip(Sw_n, (po, sw) => po - Pc_I(sw))];
                        So_n = [.. Sw_n.Select(sw => 1.0 - sw)];

                        // Recompute exact converged phase rates at producer for accurate WaterCut
                        int pIdx = Producer.Index;
                        double wiProd = alpha_well * K[pIdx] * Dz / Log(re / rw);
                        double qW_conv = (Pwells_n[0] - Pw_n[pIdx]) * wiProd * Krw(Sw_n[pIdx]) / (μw(Pw_n[pIdx]) * Bw(Pw_n[pIdx]));
                        double qO_conv = (Pwells_n[0] - Po_n[pIdx]) * wiProd * Kro(So_n[pIdx]) / (μo(Po_n[pIdx]) * Bo(Po_n[pIdx]));
                        double wcut = Abs(qW_conv + qO_conv) > 1e-12 ? (qW_conv * 100.0 / (qW_conv + qO_conv)) : 0.0;

                        P.Add(Po_n); S.Add(Sw_n);
                        ProdPwf.Add(Pwells_n[0]); InjPwf.Add(Pwells_n[1]);
                        ProdRate.Add(Qwells_n[0]); InjRate.Add(Qwells_n[1]);
                        WaterCut.Add(wcut);
                        SweepEff.Add((Sw_n.Sum() / Nblocks - Sinit) * 100.0 / (1.0 - So_r - Sinit));
                        Time.Add(Time.Last() + dt);

                        if (opts.ans.Iter < 4) dt = 1.25 * dt;
                        if (opts.ans.Iter > 8) dt = 0.5 * dt;
                        if (dt < 1e-5) throw new Exception("Time step is too small");

                        xs = [.. xn];

                        if (opts.Display)
                        {
                            Console.WriteLine($"""
                            Producer BHP: {interps(Time, ProdPwf, printtime):F2} psi
                            Injector BHP: {interps(Time, InjPwf, printtime):F2} psi
                            Pressure: 
                            {Write(interpa(Time, P, printtime))}
                            Saturation:
                            {Write(interpa(Time, S, printtime))}
                            """);
                        }
                    }

                    // =========================================================================
                    // STAGE 7: POST-PROCESSING VISUALIZATION & ANIMATION EXPORT
                    // =========================================================================
                    byte[] Animfun(int i)
                    {
                        double tFrame = Min(i * delt, EndTime);
                        Pbhp.Xdata = Vcart(Pbhp.Xdata, tFrame);
                        Pbhp.Ydata = Vcart(Pbhp.Ydata, interps(Time, ProdPwf, tFrame));

                        Prate.Xdata = Pbhp.Xdata;
                        Prate.Ydata = Vcart(Prate.Ydata, interps(Time, ProdRate, tFrame));

                        Pbsw.Xdata = Pbhp.Xdata;
                        Pbsw.Ydata = Vcart(Pbsw.Ydata, interps(Time, WaterCut, tFrame));

                        Ibhp.Xdata = Pbhp.Xdata;
                        Ibhp.Ydata = Vcart(Ibhp.Ydata, interps(Time, InjPwf, tFrame));

                        Irate.Xdata = Pbhp.Xdata;
                        Irate.Ydata = Vcart(Irate.Ydata, interps(Time, InjRate, tFrame));

                        Iswp.Xdata = Pbhp.Xdata;
                        Iswp.Ydata = Vcart(Iswp.Ydata, interps(Time, SweepEff, tFrame));

                        Sw_n = interpa(Time, S, tFrame);
                        yplot = [0, Sw_n.First(), .. Sw_n, Sw_n.Last(), 0];
                        Water.Ydata = yplot;

                        return GetFrame(800, 1000);
                    }

                    Console.WriteLine(DateTime.Now);
                    AnimationMaker(Animfun, $"1D_WaterFlooding_{rate}.gif", 30, 300);
                    Console.WriteLine(DateTime.Now);

                    CloseFig();
                }
            }
            /// </code>
            /// </BookContent>  
        }
    }
}
