using ConsoleApp1;

{
    currenctdirectory = "C:\\Users\\lateef.a.kareem\\Documents";
    Writer.Run();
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
    {
        Matrix AcademyData = new double[,]
        {
             { 601215.1090, 811788.8810, 220.1030},
             { 601250.1630, 811802.4260, 220.1030},
             { 601262.8060, 811807.5760, 220.1030},
             { 601310.4750, 811831.7880, 220.1030},
             { 601346.0960, 811854.9850, 220.1030},
             { 601381.5550, 811882.1010, 220.1030},
             { 601407.4080, 811905.8370, 220.1030},
             { 601429.4530, 811929.2120, 220.1030}
        };

        ColVec Xa = AcademyData[.., 0], Ya = AcademyData[.., 1], One = Ones(Xa.Numel);
        Matrix A = Hcart(One, Xa, Ya); ColVec b = Xa.Pow(2) + Ya.Pow(2);
        ColVec P = Mldivide(A, -b);
        double xc = -0.5 * P[1], yc = -0.5 * P[2];
        double R = Sqrt(xc * xc + yc * yc - P[0]);
        int N = Xa.Numel / 2, L = Xa.Numel - 1;
        double t0 = Atan2(Ya[0] - yc, Xa[0] - xc),
               tn = Atan2(Ya[N] - yc, Xa[N] - xc),
               tl = Atan2(Ya[L] - yc, Xa[L] - xc);

        double twoPi = 2.0 * pi;
        // Helper: Standard mathematical modulo that is always positive in [0, m)
        double Mod(double val, double m) => (val % m + m) % m;
        // Compute counter-clockwise offsets relative to t0
        double tStart = t0, dMid = Mod(tn - t0, twoPi), dEnd = Mod(tl - t0, twoPi);
        // Determine the unwrapped end angle
        double tEnd = (dMid < dEnd) ? (t0 + dEnd) : (t0 + dEnd - twoPi);
        // Generate parametric circle points
        int numArcPoints = 100;
        ColVec tArc = Linspace(tStart, tEnd, numArcPoints);
        ColVec xArc = xc + R * Cos(tArc), yArc = yc + R * Sin(tArc);


        Plot(xArc, yArc, "r", 2); HoldOn();
        Scatter(Xa, Ya, "fob"); AxisEqual();
        Scatter(xc, yc, "xk"); HoldOff(); GridOn();
        Legend(["Fitted Circle Arc", "AcademyData Points", "Center(xc, yc)"], LowerRight);
        SaveAs("AcademyData.png");

        // --- Model Parameters (Table 3.1 & Section 3.4.1) ---
        double ml = 12000.0;     // Liquid cargo mass (kg)
        double aml = 1.15;       // Elliptical trajectory semi-major axis (m)
        double bml = 0.75;       // Elliptical trajectory semi-minor axis (m)
        double cl = 850.0;       // Damping / viscosity parameter (N*s/m)
        double g = 9.81;         // Gravitational acceleration (m/s^2)

        // Turning kinematics: ay = v^2 / R
        double v = 100.0 / 3.6;        // Truck forward speed (m/s)
        double R_turn = R;             // Turning radius (m)
        double ay = (v * v) / R_turn;  // Lateral acceleration (m/s^2)

        // --- State-Space Derivative Function: d[theta, omega]/dt ---
        // t: time, x: state vector [theta (rad), theta_dot (rad/s)]
        ColVec dydt(double t, ColVec x)
        {
            double theta = x[0], omega = x[1];
            double sth = Sin(theta), cth = Cos(theta), s2th = Sin(2 * theta);

            // Numerator terms of the Trammel Pendulum Equation of Motion (Eq. 3.40)
            double inertiaMoment = ml * (Pow(aml * cth, 2) + Pow(bml * sth, 2));
            double centrifugalTerm = 0.5 * ml * (Pow(aml, 2) - Pow(bml, 2)) * Pow(omega, 2) * s2th;
            double gravityTerm = ml * g * bml * sth;
            double dampingTerm = cl * omega;
            double drivingForce = ml * ay * cth;

            // Angular acceleration: d^2(theta)/dt^2
            double alpha = (drivingForce + centrifugalTerm - gravityTerm - dampingTerm) / inertiaMoment;

            return new double[] { omega, alpha };
        }


        // Initial conditions: theta(0) = 0 rad, omega(0) = 0 rad/s
        double[] x0 = [0.0, 0.0];

        // Integration time span [0, 15] seconds
        double[] tspan = [0.0, 15.0];

        // Solve system using Dormand-Prince Ode45
        var (T, Y) = Ode45(dydt, x0, tspan);

        // Display results
        Console.WriteLine("---------------------------------------------------------");
        Console.WriteLine("  Time (s)  |  Slosh Angle (rad)  |  Angular Vel (rad/s) ");
        Console.WriteLine("---------------------------------------------------------");
        for (int i = 0; i < T.Rows; i++)
        {
            Console.WriteLine($"   {T[i],6:F3}   |      {Y[i, 0],8:F4}       |    {Y[i, 1],10:F4}");
        }
        Console.WriteLine("---------------------------------------------------------");

        // Evaluate roll moment at steady state (Equation 3.55)
        double finalTheta = Y[^1, 0], Fl = ml * ay;
        Console.WriteLine($"\nFinal steady-state liquid displacement angle: {finalTheta * (180.0 / pi):F2}°");
        Console.WriteLine($"Lateral liquid force Fl: {Fl:F1} N");

        Plot(T, Y, Linewidth: 2); GridOn();
        Xlabel("t", 16, interpreter: Latex);
        Legend(["\\theta", "\\omega"], LowerRight);
        SaveAs("Sloshing.png", 800, 400);


        double ms = 13000, mu = 7000;
        double hl = 2.05, hr = 0.85, hs = 1.50, hu = 0.53;
        double Tw = 2.05, Ts = 0.8 * Tw;
        double k = 1.2e6, M = mu + ms + ml;

        double phi_s = Atan(((hl - hr) * ml + (hs - hr) * ms) * ay / (0.5 * Ts * Ts * k));
        double[] loadtransfer = Zeros(T.Numel);
        for (int i = 0; i < loadtransfer.Length; i++)
        {
            double theta = Y[i, 0];
            double sth = Sin(theta);
            double cth = Cos(theta);
            double Num = (mu * hu + ms * hs) * ay +
                         (ml * ay + ml * g * sth) * hl +
                         (ms * hs + ml * hl * cth) * g * phi_s;
            double Den = 0.5 * Tw * M * g;
            loadtransfer[i] = Abs(Num / Den);
        }
        Plot(T, loadtransfer, Linewidth: 2);
        HoldOn(); Hline(1); HoldOff();
        SaveAs("LoadTransfer.png");
    }
    {
        Matrix SWOF = new double[,]
        {
            { 0.2000,  0.000000,  0.900000,  5.00 },
            { 0.2500,  0.003444,  0.743802,  3.20 },
            { 0.3000,  0.019484,  0.598017,  2.10 },
            { 0.3500,  0.053685,  0.463223,  1.45 },
            { 0.4000,  0.110214,  0.340083,  1.00 },
            { 0.4500,  0.192451,  0.230165,  0.70 },
            { 0.5000,  0.303102,  0.136364,  0.45 },
            { 0.5500,  0.444256,  0.062810,  0.25 },
            { 0.6000,  0.617502,  0.015702,  0.10 },
            { 0.6500,  0.650000,  0.001963,  0.02 },
            { 0.7500,  0.650000,  0.000000,  0.00 },
            { 1.0000,  0.650000,  0.000000,  0.00 }
        },
        SGOF = new double[,]
        {
            { 0.0000,  0.000000,  0.900000,  0.00 },
            { 0.0500,  0.000000,  0.900000,  0.00 },
            { 0.1000,  0.002231,  0.760000,  0.15 },
            { 0.1500,  0.010892,  0.627200,  0.35 },
            { 0.2000,  0.027582,  0.502400,  0.60 },
            { 0.3000,  0.091386,  0.284800,  1.20 },
            { 0.4000,  0.206584,  0.124800,  2.10 },
            { 0.5000,  0.385391,  0.027200,  3.40 },
            { 0.5500,  0.500479,  0.004800,  4.20 },
            { 0.6000,  0.633190,  0.000000,  5.10 },
            { 0.7500,  0.850000,  0.000000,  8.00 },
            { 0.8000,  0.850000,  0.000000,  9.00 }
        },
        PVTO_Sat = new double[,]
        {
            { 1000.0,   245.8,  1.1210,  1.4820 },
            { 1800.0,   450.2,  1.2180,  1.3120 },
            { 2200.0,   564.7,  1.2720,  1.2400 },
            { 2800.0,   728.5,  1.3540,  1.1550 },
            { 3400.0,   898.4,  1.4390,  1.0850 },
            { 4200.0,  1135.0,  1.5580,  1.0100 }
        },
        PVTG = new double[,]
        {
            {  500.0,  0.0012e-3,  5.8250e-3,  0.0139 },
            { 1000.0,  0.0035e-3,  2.8540e-3,  0.0148 },
            { 1800.0,  0.0084e-3,  1.5620e-3,  0.0162 },
            { 2200.0,  0.0118e-3,  1.2650e-3,  0.0170 },
            { 2800.0,  0.0182e-3,  0.9850e-3,  0.0180 },
            { 3400.0,  0.0264e-3,  0.8040e-3,  0.0191 },
            { 4200.0,  0.0400e-3,  0.6530e-3,  0.0205 },
            { 4600.0,  0.0450e-3,  0.6010e-3,  0.0213 },
            { 5000.0,  0.0495e-3,  0.5580e-3,  0.0220 },
        };

        var deck = new
        {
            // 1. SWOF Table [Sw, krw, krow, Pcow]
            swof = SWOF,

            // 2. SGOF Table [Sg, krg, krog, Pcog]
            sgof = SGOF,

            // 3. PVTG Table [P, Rv, Bg (rb/scf), mu_g]
            // Note: Bg converted to rb/ scf(divided by 1000)
            pvtg = PVTG,

            // 4. PVTO Saturated Line [P, Rs (scf/STB), Bo (rb/STB), mu_o (cp)]
            pvto_sat = PVTO_Sat,

            //5. PVTW Constants
            pvtw = new
            {
                pref_w = 4200.0,
                Bw_ref = 1.0250,
                cw = 3.20e-6,
                mu_w_ref = 0.450
            },
        };

        (double krw, double kro, double krg) lookup_relperm(double Sw, double Sg)
        {
            // LOOKUP_RELPERM Computes 3-phase relative permeabilities via Stone II
            var Sw_tab = deck.swof[.., 0];
            Sw = Max(Sw_tab.Min(), Min(Sw_tab.Max(), Sw));
            double krw = Interp1(Sw_tab, deck.swof[.., 1], Sw);
            double krow = Interp1(Sw_tab, deck.swof[.., 2], Sw);

            var Sg_tab = deck.sgof[.., 0];
            Sg = Max(Sg_tab.Min(), Min(Sg_tab.Max(), Sg));
            double krg = Interp1(Sg_tab, deck.sgof[.., 1], Sg);
            double krog = Interp1(Sg_tab, deck.sgof[.., 2], Sg);

            //  Stone's Model II for 3-Phase kro
            double kroc = 0.90; // kro at connate water(Sw = Swc, Sg = 0)
            double kro = Max(0.0, kroc * ((krow / kroc + krw) * (krog / kroc + krg) - (krw + krg)));
            return (krw, kro, krg);
        }

        (double Bg, double mu_g, double Rv, double Bo, double mu_o, double Rs, double Bw, double mu_w, double Pb) lookup_pvt(double p)
        {
            // LOOKUP_PVT Evaluates Bo, Bg, Bw, Rs, Rv, and viscosities at current pressure p
            var p_pvtg = deck.pvtg[.., 0];
            double Rv = Interp1(p_pvtg, deck.pvtg[.., 1], p);
            double Bg = Interp1(p_pvtg, deck.pvtg[.., 2], p);
            double mu_g = Interp1(p_pvtg, deck.pvtg[.., 3], p);

            // Saturated Oil Line(p <= pb = 4200 psia)
            var p_pvto = deck.pvto_sat[.., 0];
            double Rs, Bo, mu_o;
            double Pb = p_pvto.Last(); // Bubble point, psia
            if (p <= Pb)
            {
                Rs = Interp1(p_pvto, deck.pvto_sat[.., 1], p);
                Bo = Interp1(p_pvto, deck.pvto_sat[.., 2], p);
                mu_o = Interp1(p_pvto, deck.pvto_sat[.., 3], p);
            }
            else
            {
                // Undersaturated expansion above 4200 psia
                Rs = 1135.0;
                Bo = 1.5580 * Exp(-1.5e-5 * (p - 4200.0));
                mu_o = 1.0100 + 3.75e-5 * (p - 4200.0);
            }

            //Water PVT
            double Bw = deck.pvtw.Bw_ref * (1.0 - deck.pvtw.cw * (p - deck.pvtw.pref_w));
            double mu_w = deck.pvtw.mu_w_ref;
            return (Bg, mu_g, Rv, Bo, mu_o, Rs, Bw, mu_w, Pb);
        }

        #region 3. RESERVOIR CONSTANTS & CONSISTENT INITIALIZATION
        double N = 50.0e6;       // Initial STOIIP, STB
        double m = 0.40;         // Initial gas cap ratio
        double Pi = 4200.0;      // Initial reservoir pressure, psia
        double Pwf = 2200.0;     // Flowing BHP, psia (Pwf < Pb)
        double Swi_o = 0.20;     // Connate water in oil zone
        double Swi_g = 0.18;     // Connate water in gas cap
        double cf = 4.5e-6;      // Rock compressibility, 1/psi
        double cw = deck.pvtw.cw;// Water compressibility, 1/psi

        double Jo = 3.5;         // Well PI, STB/day/psi
        double Jaq = 120.0;      // Schilthuis aquifer index, res bbl/day/psi
        double qw_inj_rate = 0.0;
        double qg_inj_rate = 0.0;

        // Initial PVT values at discovery
        var (Bgi, _, Rvi, Boi, _, Rsi, Bwi, _, Pb) = lookup_pvt(Pi);

        // Zonal Initial Pore Volumes
        double Vpo_i = (N * Boi) / (1.0 - Swi_o);
        double Vpg_i = (m * N * Boi) / (1.0 - Swi_g);
        double Vpi = Vpo_i + Vpg_i;
        double Vwi = Vpo_i * Swi_o + Vpg_i * Swi_g;
        double Vp_hc_i = N * Boi * (1.0 + m);


        // Composite Matrix/Connate Water Compressibility referenced to Vp_hc_i
        double num_ce = (1.0 / (1.0 - Swi_o) + m / (1.0 - Swi_g)) * cf +
                        (Swi_o / (1.0 - Swi_o) + m * Swi_g / (1.0 - Swi_g)) * cw;
        double ce_bar = num_ce / (1.0 + m);

        // Total Surface Equivalent Stocks
        double N_total_i = N * (1.0 + (m * Rvi * Boi) / Bgi);
        double G_total_i = N * ((m * Boi) / Bgi + Rsi);

        // Residual Function g(y) == 0
        double Residual(double p, ColVec y)
        {
            double Np = y[0], Gp = y[1], Wp = y[2], Winj = y[3], Ginj = y[4], We = y[5];

            var (Bg, _, Rv, Bo, _, Rs, Bw, _, _) = lookup_pvt(p);

            double Vp_hc = Vp_hc_i * (1.0 - ce_bar * (Pi - p)) - We + Bw * Wp - Bw * Winj;
            double N_res = N_total_i - Np, G_res = G_total_i - Gp + Ginj;

            double det_mbo = 1.0 - Rs * Rv;
            double V_hc_req = ((N_res - Rv * G_res) * Bo + (G_res - Rs * N_res) * Bg) / det_mbo;

            return Vp_hc - V_hc_req;
        }

        double p = Pi, qo = 0.0, qg = 0.0, qw = 0.0, qw_inj = 0.0, qg_inj = 0.0, ew = 0.0;
        List<RowVec> Flows = [], Pressure = [];
        void SaveFun()
        {
            Flows.Add([qo, qg, qw, qw_inj, qg_inj, ew]);
            Pressure.Add(p);
        }

        // Verify Discovery Equilibrium
        double[] y0 = [0.0, 0.0, 0.0, 0.0, 0.0, 0.0];
        double g0 = Residual(Pi, y0);
        Console.WriteLine($"[SepalSolver] Residual check at discovery g(Pi, y0) = {g0:E6} res bbl");
        if (Abs(g0) > 1e-3)
            throw new InvalidOperationException("Inconsistent initial algebraic residual detected!");
        #endregion
        

        #region 4. ODE RHS FUNCTION DEFINITION
        ColVec Fun(double t, ColVec y)
        {
            
            double Np = y[0], Gp = y[1], Wp = y[2], Winj = y[3], Ginj = y[4], We = y[5];
            p = Fsolve(x => Residual(x, y), p);

            // 1. Thermodynamic Properties
            var (Bg, mu_g, Rv, Bo, mu_o, Rs, Bw, mu_w, Pb) = lookup_pvt(p);

            // 2. Pore & Fluid Volumes
            double Vp = Vpi * (1.0 - cf * (Pi - p));
            double Vw = Vwi * (1.0 + cw * (Pi - p)) + We - Bw * Wp + Bw * Winj;

            double N_res = N_total_i - Np;
            double G_res = G_total_i - Gp + Ginj;

            double det_mbo = 1.0 - Rs * Rv;
            double N_res_o = (N_res - Rv * G_res) / det_mbo;
            double G_res_g = (G_res - Rs * N_res) / det_mbo;

            double Vo = Max(0.0, N_res_o * Bo);
            double Vg = Max(0.0, G_res_g * Bg);

            // 3. Dynamic Saturations
            double Sw = Max(0.0, Min(1.0, Vw / Vp));
            double So = Max(0.0, Min(1.0, Vo / Vp));
            double Sg = Max(0.0, Min(1.0, 1.0 - Sw - So));

            // 4. Relative Permeabilities
            var (krw, kro, krg) = lookup_relperm(Sw, Sg);

            // 5. Inflow Performance (IPR - Vogel below bubble-point)
            qo = 0.0;
            if (p > Pwf)
            {
                double qo_max = (Jo * p) / 1.8;
                qo = qo_max * (1.0 - 0.2 * (Pwf / p) - 0.8 * Pow(Pwf / p, 2));
            }

            // 6. Dynamic Producing Ratios via Phase Mobility Ratios
            double WOR = 100, Rp = 5e4;
            if (kro > 1e-6)
            {
                double M_wo = (krw / kro) * (mu_o / mu_w);
                WOR = M_wo * (Bo / Bw);

                double M_go = (krg / kro) * (mu_o / mu_g);
                Rp = (M_go * (Bo / Bg) + Rs) / (1.0 + Rv * M_go * (Bo / Bg));
            }

            qw = WOR * qo;
            qg = Rp * qo;

            // 7. Aquifer Encroachment & Injection Rates
            ew = Jaq * Max(0.0, Pi - p);
            qw_inj = qw_inj_rate;
            qg_inj = qg_inj_rate;

            // Return RHS: [dNp/dt; dGp/dt; dWp/dt; dWinj/dt; dGinj/dt; dWe/dt]
            return [qo, qg, qw, qw_inj, qg_inj, ew];
        }
        #endregion

        #region 5. SOLVE VIA SEPALSOLVER ODE45

        double tStart = 0.0;
        double tEnd = 365.25 * 5.0; // 10-year production timeline
        double[] tspan = Linspace(tStart, tEnd, 240);
        var Opts = Odeset(OutputFun: () => SaveFun());
        Console.WriteLine("[SepalSolver] Integrating 6-state ODE system with Ode45...");
        (var T, var Y) = Ode45(Fun, y0, tspan, Opts);

        Console.WriteLine($"[SepalSolver] Integration complete across {T.Numel} accepted steps.");
        Console.WriteLine($"[SepalSolver] Final Pressure at Year {T[^1]/365.25}: {Pressure[^1]:F2} psia");
        Console.WriteLine($"[SepalSolver] Final Cumulative Oil Produced (Np): {Y[^1, 0] / 1e6:F3} MMSTB");
        Console.WriteLine($"[SepalSolver] Final Cumulative Gas Produced (Gp): {Y[^1, 1] / 1e9:F3} Bscf");
        Console.WriteLine($"[SepalSolver] Final Cumulative Water Influx (We): {Y[^1, 5] / 1e6:F3} MM res bbl");
        #endregion

        Subplot(3, 2, 0); Plot(T, Y[.., 0], Linewidth: 2);
        Xlabel("Time (days)", interpreter: Latex);
        Ylabel("Cumulative Oil Produced (STB)", interpreter: Latex);

        Subplot(3, 2, 1); Plot(T, Y[.., 1], Linewidth: 2);
        Xlabel("Time (days)", interpreter: Latex);
        Ylabel("Cumulative Gas Produced (scf)", interpreter: Latex);

        Subplot(3, 2, 2); Plot(T, Y[.., 2], Linewidth: 2);
        Xlabel("Time (days)", interpreter: Latex);
        Ylabel("Cumulative Water Produced (STB)", interpreter: Latex);

        Subplot(3, 2, 3); Plot(T, Y[.., 5], Linewidth: 2);
        Xlabel("Time (days)", interpreter: Latex);
        Ylabel("Cumulative Water Influx (STB)", interpreter: Latex);

        Subplot(3, 2, [4, 5]); Plot(T, Pressure, Linewidth: 2);
        Xlabel("Time (days)", interpreter: Latex);
        Ylabel("Pressure", interpreter: Latex);

        SaveAs("MaterialBalanceOde.png", 800, 1200);
    }
    {
        // =========================================================================
        // Pipeline Staggered Pure ODE Formulation for SepalSolver (Index 0)
        // Integrated via Stiff Implicit Solver: Ode43s
        // =========================================================================
        int N = 30; // 30 spatial cells
        double L = 3000.0, D = 0.254, A = pi * D * D / 4.0, g = 9.81, theta = 0.0;
        double roughness = 4.57e-5;
        double rho_o = 860.0, rho_c = 720.0, c_o = 1300.0, c_c = 1050.0;
        double mu_o = 12.0e-3, mu_c = 0.6e-3, Ks = 0.065;
        double p_inlet = 5.0e6, p_sep = 1.8e6, Cv_base = 0.0055, valve_closure_time = 45.0;
        double psi_c_base = 0.15, psi_c_slug = 0.45;
        double dx = L / N;

        int totalVars = 3 * N; // Pure ODE: N pressures, N compositions, N face flows (q_0 .. q_{N-1})

        // 1. Initial State Vector Setup
        double[] y0 = Zeros(totalVars);
        for (int i = 0; i < N; i++)
        {
            y0[i] = p_inlet - (1.2e6) * ((i + 0.5) / N); // Cell pressure p_i
            y0[N + i] = psi_c_base;                      // Cell condensate fraction psi_i
            y0[2 * N + i] = 0.052;                       // Interface volumetric flow q_i
        }

        // 2. Pure ODE Right-Hand Side
        ColVec RhsFun(double t, ColVec y)
        {
            ColVec dy = Zeros(totalVars);
            double psi_in = (t >= 20.0 && t <= 60.0) ? psi_c_slug : psi_c_base;

            // Dynamic outlet valve flow explicitly computed at Face N
            double tau = Min(t / valve_closure_time, 1.0);
            double Cv_t = Cv_base * (1.0 - 0.70 * tau);
            double delta_p = Max(y[N - 1] - p_sep, 0.0);
            double q_outlet = Cv_t * Sqrt(delta_p);

            // ---------------------------------------------------------------------
            // A. Cell Centers (0 .. N-1): Mass Conservation & Upwind Convection
            // ---------------------------------------------------------------------
            for (int i = 0; i < N; i++)
            {
                double psi_i = Clamp(y[N + i], 0.0, 1.0);
                double volC = psi_i / rho_c;
                double volO = (1.0 - psi_i) / rho_o;
                double phi_c = volC / (volC + volO);
                double Sv = Ks * phi_c * (1.0 - phi_c) * Pow((rho_o - rho_c) / rho_o, 2.0);
                double rho_m = (1.0 / (volC + volO)) / (1.0 - Sv);
                double cm_speed = psi_i * c_c + (1.0 - psi_i) * c_o;
                double Cm = 1.0 / (rho_m * cm_speed * cm_speed);

                // Interface flows bounding cell i
                double q_left = y[2 * N + i];
                double q_right = (i == N - 1) ? q_outlet : y[2 * N + i + 1];

                // dp/dt = -(1 / (A * Cm)) * dq/dx
                double dq_dx = (q_right - q_left) / dx;
                dy[i] = -(1.0 / (A * Cm)) * dq_dx;

                // Upwind Convective Species Transport: dpsi/dt = -(u) * dpsi/dx
                double q_avg = 0.5 * (q_left + q_right);
                double psi_up = (i == 0) ? psi_in : y[N + i - 1];
                double dpsi_dx = (psi_i - psi_up) / dx;
                dy[N + i] = -(q_avg / A) * dpsi_dx;
            }

            // ---------------------------------------------------------------------
            // B. Interface Momentum Balance (Faces 0 .. N-1)
            // ---------------------------------------------------------------------
            for (int j = 0; j < N; j++)
            {
                double dp_dx;
                double psi_f;

                if (j == 0)
                {
                    // Inlet Face 0: Pressure gradient from p_inlet to center of cell 0 (dx/2)
                    dp_dx = (y[0] - p_inlet) / (0.5 * dx);
                    psi_f = y[N];
                }
                else
                {
                    // Interior Faces 1 .. N-1: Gradient between cell centers (dx)
                    dp_dx = (y[j] - y[j - 1]) / dx;
                    psi_f = 0.5 * (y[N + j - 1] + y[N + j]);
                }

                double volC = psi_f / rho_c;
                double volO = (1.0 - psi_f) / rho_o;
                double phi_c = volC / (volC + volO);
                double Sv = Ks * phi_c * (1.0 - phi_c) * Pow((rho_o - rho_c) / rho_o, 2.0);
                double rho_mf = (1.0 / (volC + volO)) / (1.0 - Sv);
                double mu_mf = Pow(psi_f * Cbrt(mu_c) + (1.0 - psi_f) * Cbrt(mu_o), 3.0);

                double q_val = y[2 * N + j];
                double vel = Abs(q_val) / A;
                double Re = Max(rho_mf * vel * D / mu_mf, 10.0);

                double th1 = Pow(-2.457 * Log(Pow(7.0 / Re, 0.9) + 0.27 * (roughness / D)), 16.0);
                double th2 = Pow(37530.0 / Re, 16.0);
                double fm = 8.0 * Pow(Pow(8.0 / Re, 12.0) + Pow(th1 + th2, -1.5), 1.0 / 12.0);

                double friction = (fm / (2.0 * D * A)) * Abs(q_val) * q_val;
                double gravity = A * g * Sin(theta);

                // dq/dt = -(A / rho_m) * dp/dx - friction - gravity
                dy[2 * N + j] = -(A / rho_mf) * dp_dx - friction - gravity;
            }

            return dy;
        }

        // 3. Solve Stiff Pure ODE System via Ode43s
        double[] tSpan = Linspace(0.0, 150.0, 151);
        var opt = Odeset( RelTol: 1e-4, AbsTol: 1e-5, Stats: true);
        (ColVec T, Matrix Y) = Ode43s(RhsFun, y0, tSpan, opt);

        // 4. Post-Processing: Extract Profiles
        Matrix P_bar = Y[.., 0..N] * 1e-5;       // Pressure in bar
        Matrix Psi_sol = Y[.., N..(2 * N)];      // Condensate mass fraction [-]
        ColVec Q_inlet = Y[.., 2 * N] * 3600.0;  // Inlet flow rate [m^3/h]

        // Reconstruct outlet flow rate history via valve equation
        ColVec Q_outlet = Zeros(T.Numel);
        for (int k = 0; k < T.Numel; k++)
        {
            double tau = Min(T[k] / valve_closure_time, 1.0);
            double Cv_t = Cv_base * (1.0 - 0.70 * tau);
            double delta_p = Max(Y[k, N - 1] - p_sep, 0.0);
            Q_outlet[k] = (Cv_t * Sqrt(delta_p)) * 3600.0;
        }

        // 5. Visualization: 3 Subplots (Matching MATLAB styling)
        Subplot(1, 3, 0);
        Plot(tSpan, P_bar[.., 0], "b", Linewidth: 2); GridOn(); HoldOn();
        Plot(tSpan, P_bar[.., N - 1], "--r", Linewidth: 2);
        Title("Pressure Response"); Xlabel("Time (s)"); Ylabel("Pressure (bar)");
        Legend(["Inlet Cell", "Outlet Cell"], UpperRight);

        Subplot(1, 3, 1);
        Plot(tSpan, Psi_sol[.., 0], "b", Linewidth: 2); GridOn(); HoldOn();
        Plot(tSpan, Psi_sol[.., N / 2], "k", Linewidth: 2);
        Plot(tSpan, Psi_sol[.., N - 1], "--r", Linewidth: 2);
        Title("Condensate Slug Advection"); Xlabel("Time (s)"); Ylabel("\\psi_c (-)");
        Legend(["x \\approx 0", "x \\approx L/2", "x \\approx L"], UpperRight);

        Subplot(1, 3, 2);
        Plot(tSpan, Q_inlet, "b", Linewidth: 2); GridOn(); HoldOn();
        Plot(tSpan, Q_outlet, "--r", Linewidth: 2);
        Title("Volumetric Flow Rates"); Xlabel("Time (s)"); Ylabel("Flow Rate (m^3/h)");
        Legend(["Inlet Rate", "Outlet Delivery"], UpperRight);

        SaveAs("Staggered_Pipeline_PureODE_3Plots.png");
        CloseFig();
    }
    {
        // =========================================================================
        // Pipeline Staggered DAE Formulation for SepalSolver
        // =========================================================================
        int N = 30; // 30 spatial cells
        double L = 3000.0, D = 0.254, A = pi * D * D / 4.0, g = 9.81, theta = 0.0;
        double roughness = 4.57e-5;
        double rho_o = 860.0, rho_c = 720.0, c_o = 1300.0, c_c = 1050.0;
        double mu_o = 12.0e-3, mu_c = 0.6e-3, Ks = 0.065;
        double p_inlet = 5.0e6, p_sep = 1.8e6, Cv_base = 0.0055, valve_closure_time = 45.0;
        double psi_c_base = 0.15, psi_c_slug = 0.45;
        double dx = L / N;

        int totalVars = 2 * N + (N + 1);

        // Build Initial States
        double[] y0 = Zeros(totalVars);
        for (int i = 0; i < N; i++)
        {
            y0[i] = p_inlet - (1.2e6) * ((i + 0.5) / N); // p_i
            y0[N + i] = psi_c_base;                       // psi_i
        }
        for (int j = 0; j <= N; j++)
        {
            y0[2 * N + j] = 0.052;                        // q_j
        }

        // Build Singular Mass Matrix (Index-1 DAE)
        Matrix Mass = Eye(totalVars);
        Mass[2 * N, 2 * N] = 0.0;           // Inlet face algebraic
        Mass[totalVars - 1, totalVars - 1] = 0.0; // Outlet face algebraic

        // RHS Function
        ColVec RhsFun(double t, ColVec y)
        {
            ColVec dy = Zeros(totalVars);
            double psi_in = (t >= 20.0 && t <= 60.0) ? psi_c_slug : psi_c_base;

            // 1. Continuity & Upwind Species (Cells 0..N-1)
            for (int i = 0; i < N; i++)
            {
                double psi_i = Clamp(y[N + i], 0.0, 1.0);
                double volC = psi_i / rho_c;
                double volO = (1.0 - psi_i) / rho_o;
                double phi_c = volC / (volC + volO);
                double Sv = Ks * phi_c * (1.0 - phi_c) * Pow((rho_o - rho_c) / rho_o, 2.0);
                double rho_m = (1.0 / (volC + volO)) / (1.0 - Sv);
                double cm_speed = psi_i * c_c + (1.0 - psi_i) * c_o;
                double Cm = 1.0 / (rho_m * cm_speed * cm_speed);

                double q_left = y[2 * N + i];
                double q_right = y[2 * N + i + 1];
                double dq_dx = (q_right - q_left) / dx;
                dy[i] = -(1.0 / (A * Cm)) * dq_dx;

                double q_avg = 0.5 * (q_left + q_right);
                double psi_up = (i == 0) ? psi_in : y[N + i - 1];
                double dpsi_dx = (psi_i - psi_up) / dx;
                dy[N + i] = -(q_avg / A) * dpsi_dx;
            }

            // 2. Inlet Boundary Algebraic Condition
            dy[2 * N] = y[0] - p_inlet;

            // 3. Interior Interface Momentum (Faces 1..N-1)
            for (int j = 1; j < N; j++)
            {
                double dp_dx = (y[j] - y[j - 1]) / dx;
                double psi_f = 0.5 * (y[N + j - 1] + y[N + j]);
                double volC = psi_f / rho_c;
                double volO = (1.0 - psi_f) / rho_o;
                double phi_c = volC / (volC + volO);
                double Sv = Ks * phi_c * (1.0 - phi_c) * Pow((rho_o - rho_c) / rho_o, 2.0);
                double rho_mf = (1.0 / (volC + volO)) / (1.0 - Sv);
                double mu_mf = Pow(psi_f * Cbrt(mu_c) + (1.0 - psi_f) * Cbrt(mu_o), 3.0);

                double q_val = y[2 * N + j];
                double vel = Abs(q_val) / A;
                double Re = Max(rho_mf * vel * D / mu_mf, 10.0);

                double th1 = Pow(-2.457 * Log(Pow(7.0 / Re, 0.9) + 0.27 * (roughness / D)), 16.0);
                double th2 = Pow(37530.0 / Re, 16.0);
                double fm = 8.0 * Pow(Pow(8.0 / Re, 12.0) + Pow(th1 + th2, -1.5), 1.0 / 12.0);

                double friction = (fm / (2.0 * D * A)) * Abs(q_val) * q_val;
                double gravity = A * g * Sin(theta);

                dy[2 * N + j] = -(A / rho_mf) * dp_dx - friction - gravity;
            }

            // 4. Outlet Valve Boundary Algebraic Condition
            double tau = Min(t / valve_closure_time, 1.0);
            double Cv_t = Cv_base * (1.0 - 0.70 * tau);
            double delta_p = Max(y[N - 1] - p_sep, 0.0);
            double q_valve = Cv_t * Sqrt(delta_p);

            dy[totalVars - 1] = y[totalVars - 1] - q_valve;

            return dy;
        }

        // Integrate using SepalSolver DAE engine
        double[] tSpan = Linspace(0.0, 150.0, 151);
        (ColVec T, Matrix Y) = Ode43a(RhsFun, Mass, y0, tSpan);

        // Visualizing
        ColVec xCell = Linspace(dx / 2.0, L - dx / 2.0, N);
        Matrix P_bar = Y[.., 0..(N - 1)] * 1e-5;

        Subplot(1, 2, 0);
        Plot(tSpan, P_bar[.., 0], Linewidth: 2); GridOn();
        Title("Inlet Pressure [bar]"); Xlabel("Time (s)");

        Subplot(1, 2, 1);
        Plot(tSpan, Y[.., totalVars - 1] * 3600, Linewidth: 2); GridOn();
        Title("Delivery Rate [m^3/h]"); Xlabel("Time (s)");
        SaveAs("Staggered_Pipeline_Results.png");
        CloseFig();
    }
    {
        // =========================================================================
        // 1. Pipeline Physical & Fluid Parameters
        // =========================================================================
        double L = 3000.0;                  // Pipeline length [m]
        double D = 0.254;                   // 10-inch diameter [m]
        double A = pi * D * D / 4.0;        // Area [m^2]
        double g = 9.81;                    // Gravity [m/s^2]
        double theta = 0.0;                 // Horizontal inclination [rad]
        double roughness = 4.57e-5;         // Steel absolute roughness [m]

        // Fluid physical properties
        double rho_o = 860.0;               // Crude oil density [kg/m^3]
        double rho_c = 720.0;               // Condensate density [kg/m^3]
        double c_o = 1300.0;                // Sound speed in crude [m/s]
        double c_c = 1050.0;                // Sound speed in condensate [m/s]
        double mu_o = 12.0e-3;              // Crude dynamic viscosity [Pa.s]
        double mu_c = 0.6e-3;               // Condensate viscosity [Pa.s]
        double Ks = 0.065;                  // API MPMS 12.3 shrinkage coefficient

        // Operational & Boundary parameters
        double p_inlet = 5.0e6;             // Inlet pressure: 50 bar [Pa]
        double p_sep = 1.8e6;               // Delivery separator pressure: 18 bar [Pa]
        double Cv_base = 0.0055;            // Valve flow coefficient
        double valve_closure_time = 45.0;   // Valve stroke duration [s]
        double psi_c_base = 0.15;           // Baseline condensate fraction
        double psi_c_slug = 0.45;           // Condensate slug fraction

        // Grid Setup
        int m = 0;                          // Slab / Cartesian coordinates
        int nNodes = 61;                    // 61 nodes
        double dx = L / (nNodes - 1);       // Mesh spacing [m]
        ColVec xMesh = Linspace(0.0, L, nNodes);
        ColVec tMesh = Linspace(0.0, 150.0, 7); // Time snapshots

        // =========================================================================
        // 2. Auxiliary Thermodynamic & Friction Routines
        // =========================================================================
        (double rho_m, double cm_speed, double Cm, double mu_m) BlendProperties(double psi_c)
        {
            psi_c = Clamp(psi_c, 0.0, 1.0);
            double volC = psi_c / rho_c;
            double volO = (1.0 - psi_c) / rho_o;
            double phi_c = volC / (volC + volO);

            // API MPMS 12.3 shrinkage factor
            double densityContrast = Pow((rho_o - rho_c) / rho_o, 2.0);
            double Sv = Ks * phi_c * (1.0 - phi_c) * densityContrast;

            // Actual blended density
            double rho_ideal = 1.0 / (volC + volO);
            double rho_m = rho_ideal / (1.0 - Sv);

            // Effective sonic velocity & compressibility
            double cm_speed = psi_c * c_c + (1.0 - psi_c) * c_o;
            double Cm = 1.0 / (rho_m * cm_speed * cm_speed);

            // Kendall-Monroe 1/3 blending viscosity
            double mu_m = Pow(psi_c * Cbrt(mu_c) + (1.0 - psi_c) * Cbrt(mu_o), 3.0);

            return (rho_m, cm_speed, Cm, mu_m);
        }

        double ChurchillFriction(double Re, double rel_rough)
        {
            double th1 = Pow(-2.457 * Log(Pow(7.0 / Re, 0.9) + 0.27 * rel_rough), 16.0);
            double th2 = Pow(37530.0 / Re, 16.0);
            return 8.0 * Pow(Pow(8.0 / Re, 12.0) + Pow(th1 + th2, -1.5), 1.0 / 12.0);
        }

        // =========================================================================
        // 3. Robust PDE System with Characteristic Numerical Dissipation
        // =========================================================================
        (ColVec c, ColVec f, ColVec s) PdeFun(double x, double t, ColVec u, ColVec dudx)
        {
            double press = u[0];
            double psi_c = Clamp(u[1], 0.0, 1.0);
            double q = u[2];

            double dpdx = dudx[0];
            double dpsi_cdx = dudx[1];
            double dqdx = dudx[2];

            var (rho_m, cm_speed, Cm, mu_m) = BlendProperties(psi_c);

            double vel = Abs(q) / A;
            double Re = Max(rho_m * vel * D / mu_m, 10.0);
            double fm = ChurchillFriction(Re, roughness / D);

            // Characteristic acoustic dissipation (Rusanov / Lax-Friedrichs scaling)
            double eps_p_char = (dx * cm_speed) / (2.0 * rho_m * cm_speed * cm_speed);
            double eps_q_char = (dx * cm_speed) / 2.0;

            // Upwind numerical diffusion for species transport to satisfy grid Peclet limit
            double D_upwind = Max(0.05, 0.5 * vel * dx);

            // Capacity vector c: [Cm, 1, 1]'
            ColVec cVec = [Cm, 1.0, 1.0];

            // Regularized acoustic flux vector f
            ColVec fVec = [ -q / A + eps_p_char * dpdx,
                            D_upwind * dpsi_cdx,
                            -(A / rho_m) * press + eps_q_char * dqdx];

            // Momentum friction and gravity source terms
            double frictionHead = (fm / (2.0 * D * A)) * Abs(q) * q;
            double gravityHead = A * g * Sin(theta);

            // Source vector s
            ColVec sVec = [ 0.0,
                            -(q / A) * dpsi_cdx,
                            -frictionHead - gravityHead];

            return (cVec, fVec, sVec);
        }

        // =========================================================================
        // 4. Consistent Initial Conditions
        // =========================================================================
        ColVec IcFun(double x)
        {
            // Hydrostatic / Steady frictional drop
            double p_init = p_inlet - (1.1e6) * (x / L);
            double psi_init = psi_c_base;
            double q_init = 0.052; // ~52 L/s (~187 m^3/h)

            double[] ic = [p_init, psi_init, q_init];
            return ic;
        }

        // =========================================================================
        // 5. Well-Posed Acoustic Boundary Conditions
        // =========================================================================
        (ColVec pl, ColVec ql, ColVec pr, ColVec qr) BcFun(double xLeft, ColVec uLeft, double xRight, ColVec uRight, double t)
        {
            // Left Boundary (x = 0):
            // Prescribe inlet pressure and incoming condensate composition
            double psi_inlet_t = (t >= 20.0 && t <= 60.0) ? psi_c_slug : psi_c_base;

            // Dirichlet on p and psi_c; momentum balance passes through interior flux
            double[] pl = [uLeft[0] - p_inlet, uLeft[1] - psi_inlet_t, 0.0];
            double[] ql = [0.0, 0.0, 1.0];

            // Right Boundary (x = L):
            // Downstream choke valve throttling
            double tau = Min(t / valve_closure_time, 1.0);
            double Cv_t = Cv_base * (1.0 - 0.70 * tau);
            double delta_p = Max(uRight[0] - p_sep, 0.0);
            double q_valve = Cv_t * Sqrt(delta_p);

            // Zero gradient for pressure and composition; Dirichlet on valve flow rate q
            double[] pr = [0.0, 0.0, uRight[2] - q_valve];
            double[] qr = [1.0, 1.0, 0.0];

            return (pl, ql, pr, qr);
        }

        // =========================================================================
        // 6. Execution Call
        // =========================================================================
        (ColVec t, Matrix[] Ys) = Pdepe(m, PdeFun, IcFun, BcFun, xMesh, tMesh);

        Matrix P_sol = Ys[0] * 1e-5; // Convert Pa -> bar
        Matrix Psi_sol = Ys[1];        // Condensate mass fraction [-]
        Matrix Q_sol = Ys[2] * 3600; // Convert m^3/s -> m^3/h

        // =========================================================================
        // 7. Subplots & Visualization
        // =========================================================================
        Subplot(1, 3, 0);
        Plot(xMesh, P_sol, Linewidth: 2); GridOn();
        Title("Acoustic Pressure Transients p(x,t)");
        Xlabel("Distance along Pipeline (m)"); Ylabel("Pressure (bar)");
        Legend(t.Select(ti => $"t = {ti:0.0} s"), UpperRight);

        Subplot(1, 3, 1);
        Plot(xMesh, Psi_sol, Linewidth: 2); GridOn();
        Title("Condensate Slug Transport \\psi_c(x,t)");
        Xlabel("Distance along Pipeline (m)"); Ylabel("Mass Fraction (-)");
        Legend(t.Select(ti => $"t = {ti:0.0} s"), UpperRight);

        Subplot(1, 3, 2);
        Plot(xMesh, Q_sol, Linewidth: 2); GridOn();
        Title("In-Situ Volumetric Flow Rate q(x,t)");
        Xlabel("Distance along Pipeline (m)"); Ylabel("Flow Rate (m^3/h)");
        Legend(t.Select(ti => $"t = {ti:0.0} s"), UpperRight);

        SaveAs("Pipeline_Shrinkage_Pdepe_Stabilized.png");
        CloseFig();
    }
    {
        // Damping Systems
        double stiffness = 2.5, damping = 0.2, mass = 1.0, k = stiffness / mass,
            c = damping / mass, t = 0, dt = 1.0 / 15;
        ColVec Dynamic(ColVec y) => new double[] { y[1], -(k * y[0] + c * y[1]) / mass };
        ColVec Evolve(ColVec y, double t) => rk4((t, y) => Dynamic(y), t, y, dt);
        double[] y0 = [1.5, 0]; ColVec y = y0;

        HoldOn();
        var rec = Rectangle([-4, -7, 3, 7], 0.5); rec.FillColor = [0.2, 0.2, 0.2];
        rec = Rectangle([-0.5, -3.5, 1, 8.5], 0.1); rec.FillColor = [0.7, 0.7, 0.7];
        rec = Rectangle([-1, -4, 2, 1], 1); rec.FillColor = [0.0, 0.0, 0.0];
        var body = Rectangle([-0.9, y[0] - 0.5, 1.8, 3], 0.2); body.FillColor = [0.0, 0.0, 0.0];
        var Marker = Fill([1.5, 1.5, 2], [2.2, 2.8, 2.5], "r");
        ColVec my = Marker.Ydata - y[0],
            z = Linspace(-3, 1, 321),
            w = ((z + 3) * 4 * pi) % (2 * pi),
            x = 0.7 * Sin(w);
        x[0.75 * pi < w & w < 1.25 * pi] = double.NaN;
        var Spring = Plot(x, z, "k", 5);
        Plot([1.5, 14], [1, 1], "k");
        Plot([2, 2], [-2, 4], "k");
        var plt = Plot([2], [2.5], "r", 3);
        Axis([-5, 15, -8, 6]);
        HoldOff(); AxisOff();

        byte[] AnimFunc(int i)
        {
            y = Evolve(y, t); t += dt;
            body.Y = y[0] - 0.5;
            Spring.Ydata = Linspace(-3, y[0] - 0.5, 321);
            Marker.Ydata = my + y[0];
            plt.Xdata = Vcart(2, plt.Xdata + 0.02);
            plt.Ydata = Vcart(y[0] + 1, plt.Ydata);
            Axis([-5, 15, -8, 6]);
            return GetFrame(800, 560);
        }
        AnimationMaker(AnimFunc, "Damper-Simulation.gif", 30, 200);
        CloseFig();
    }
    {
        //Matrix AcademyData = new double[,] {
        //    { 601215.1090, 811788.8810, 220.1030},
        //    { 601250.1630, 811802.4260, 220.1030},
        //    { 601262.8060, 811807.5760, 220.1030},
        //    { 601310.4750, 811831.7880, 220.1030},
        //    { 601346.0960, 811854.9850, 220.1030},
        //    { 601381.5550, 811882.1010, 220.1030},
        //    { 601407.4080, 811905.8370, 220.1030},
        //    { 601429.4530, 811929.2120, 220.1030}
        //};

        //ColVec Xa = AcademyData[.., 0], Ya = AcademyData[.., 1], One = Ones(Xa.Numel);
        //Matrix A = Hcart(One, Xa, Ya); ColVec b = Xa.Pow(2) + Ya.Pow(2);
        //ColVec P = Mldivide(A, -b);
        //double xc = -0.5 * P[1], yc = -0.5 * P[2];
        //double R = Sqrt(xc * xc + yc * yc - P[0]);
        //int N = Xa.Numel/2, L = Xa.Numel - 1;
        //double t0 = Atan2(Ya[0] - yc, Xa[0] - xc),
        //       tn = Atan2(Ya[N] - yc, Xa[N] - xc), 
        //       tl = Atan2(Ya[L] - yc, Xa[L] - xc);

        //double twoPi = 2.0 * pi;
        //// Helper: Standard mathematical modulo that is always positive in [0, m)
        //double Mod(double val, double m) => (val % m + m) % m;
        //// Compute counter-clockwise offsets relative to t0
        //double tStart = t0, dMid = Mod(tn - t0, twoPi), dEnd = Mod(tl - t0, twoPi);
        //// Determine the unwrapped end angle
        //double tEnd = (dMid < dEnd) ? (t0 + dEnd) : (t0 + dEnd - twoPi);
        //// Generate parametric circle points
        //int numArcPoints = 100;
        //ColVec tArc = Linspace(tStart, tEnd, numArcPoints);
        //ColVec xArc = xc + R * Cos(tArc), yArc = yc + R * Sin(tArc);


        //Plot(xArc, yArc, "r", 2); HoldOn();
        //Scatter(Xa, Ya, "fob"); AxisEqual();
        //Scatter(xc, yc, "xk"); HoldOff(); GridOn();
        //Legend(["Fitted Circle Arc", "AcademyData Points", "Center(xc, yc)"], LowerRight);
        //SaveAs("AcademyData.png");

        //// --- Model Parameters (Table 3.1 & Section 3.4.1) ---
        //double ml = 12000.0;     // Liquid cargo mass (kg)
        //double aml = 1.15;       // Elliptical trajectory semi-major axis (m)
        //double bml = 0.75;       // Elliptical trajectory semi-minor axis (m)
        //double cl = 850.0;       // Damping / viscosity parameter (N*s/m)
        //double g = 9.81;         // Gravitational acceleration (m/s^2)

        //// Turning kinematics: ay = v^2 / R
        //double v = 100.0 / 3.6;        // Truck forward speed (m/s)
        //double R_turn = R;             // Turning radius (m)
        //double ay = (v * v) / R_turn;  // Lateral acceleration (m/s^2)

        //// --- State-Space Derivative Function: d[theta, omega]/dt ---
        //// t: time, x: state vector [theta (rad), theta_dot (rad/s)]
        //double[] dydt(double t, double[] x)
        //{
        //    double theta = x[0], omega = x[1];
        //    double sth = Sin(theta), cth = Cos(theta), s2th = Sin(2 * theta);

        //    // Numerator terms of the Trammel Pendulum Equation of Motion (Eq. 3.40)
        //    double inertiaMoment = ml * (Pow(aml * cth, 2) + Pow(bml * sth, 2));
        //    double centrifugalTerm = 0.5 * ml * (Pow(aml, 2) - Pow(bml, 2)) * Pow(omega, 2) * s2th;
        //    double gravityTerm = ml * g * bml * sth;
        //    double dampingTerm = cl * omega;
        //    double drivingForce = ml * ay * cth;

        //    // Angular acceleration: d^2(theta)/dt^2
        //    double alpha = (drivingForce + centrifugalTerm - gravityTerm - dampingTerm) / inertiaMoment;

        //    return [omega, alpha];
        //}
        

        //// Initial conditions: theta(0) = 0 rad, omega(0) = 0 rad/s
        //double[] x0 = [0.0, 0.0];

        //// Integration time span [0, 15] seconds
        //double[] tspan = [0.0, 15.0];

        //// Solve system using Dormand-Prince Ode45
        //var (T, Y, result) = Ode45(dydt, x0, tspan);

        //// Display results
        //Console.WriteLine("---------------------------------------------------------");
        //Console.WriteLine("  Time (s)  |  Slosh Angle (rad)  |  Angular Vel (rad/s) ");
        //Console.WriteLine("---------------------------------------------------------");
        //for (int i = 0; i < T.Rows; i ++)
        //{
        //    Console.WriteLine($"   {T[i],6:F3}   |      {Y[i, 0],8:F4}       |    {Y[i, 1], 10:F4}");
        //}
        //Console.WriteLine("---------------------------------------------------------");

        //// Evaluate roll moment at steady state (Equation 3.55)
        //double finalTheta = Y[^1, 0], Fl = ml * ay;
        //Console.WriteLine($"\nFinal steady-state liquid displacement angle: {finalTheta * (180.0 / pi):F2}°");
        //Console.WriteLine($"Lateral liquid force Fl: {Fl:F1} N");

        //Plot(T, Y, Linewidth: 2); GridOn();
        //Xlabel("t", 16, interpreter: Latex);
        //Legend(["\\theta", "\\omega"], Latex, LowerRight);
        //SaveAs("Sloshing.png", 800, 400);


        //double ms = 13000, mu = 7000;              
        //double hl = 2.05, hr = 0.85, hs = 1.50, hu = 0.53;
        //double Tw = 2.05, Ts = 0.8*Tw;
        //double k = 1.2e6, M = mu + ms + ml;

        //double phi_s = Atan(((hl - hr) * ml + (hs - hr) * ms) * ay / (0.5 * Ts * Ts * k));
        //double[] loadtransfer = Zeros(T.Numel);
        //for (int i = 0; i < loadtransfer.Length; i++)
        //{
        //    double theta = Y[i, 0];
        //    double sth = Sin(theta);
        //    double cth = Cos(theta);
        //    double Num = (mu * hu + ms * hs) * ay +
        //                 (ml * ay + ml * g * sth) * hl +
        //                 (ms * hs + ml * hl * cth) * g * phi_s;
        //    double Den = 0.5 * Tw * M * g;
        //    loadtransfer[i] = Abs(Num / Den);
        //}
        //Plot(T, loadtransfer, Linewidth:2); 
        //HoldOn(); Hline(1); HoldOff();
        //SaveAs("LoadTransfer.png");
    }
    {
        //Matrix SokaData = new double[,] {
        //    { 598269.4060, 810797.2160, 166.1960 },
        //    { 598305.5150, 810813.8480, 166.1960 },
        //    { 598352.8090, 810834.8940, 166.1960 },
        //    { 598458.0790, 810885.9570, 166.1960 },
        //    { 598478.7020, 810895.1330, 166.1960 },
        //    { 598539.9770, 810919.4400, 166.1960 },
        //    { 598595.4410, 810944.5260, 166.1960 }
        //};
        //Plot(SokaData[.., 0], SokaData[.., 1], Linewidth: 2);
        //AxisEqual();
        //SaveAs("SokaData.png");

        //Matrix BolujiData = new double[,] {
        //    { 600021.6030, 811298.6000, 193.8410 },
        //    { 600062.7830, 811324.2110, 193.8410 },
        //    { 600117.6140, 811356.6960, 193.8410 },
        //    { 600161.0940, 811384.3590, 193.8410 }
        //};
        //Plot(BolujiData[.., 0], BolujiData[.., 1], Linewidth: 2);
        //AxisEqual();
        //SaveAs("BolujiData.png");
    }
    {
        //// Vehicle parameters
        //double ms = 320.0;   // Sprung quarter-chassis mass (kg)
        //double mu = 45.0;    // Unsprung wheel assembly mass (kg)
        //double ks = 16000.0; // Suspension spring rate (N/m)
        //double kt = 120000.0;// Tire stiffness (N/m)
        //double cs = 1350.0;  // Shock absorber damping rate (N.s/m)

        //// State vector y: [zs (m), vs (m/s), zu (m), vu (m/s)]
        //Func<double, double[], double[]> quarterCarODE = (t, y) =>
        //{
        //    // Road obstacle profile: 10cm pothole bump between 0.4s and 0.6s
        //    double z_road = (t >= 0.4 && t <= 0.6) ? 0.10 : 0.0;

        //    double zs = y[0], vs = y[1];
        //    double zu = y[2], vu = y[3];

        //    double d2zs_dt2 = (-ks * (zs - zu) - cs * (vs - vu)) / ms;
        //    double d2zu_dt2 = (ks * (zs - zu) + cs * (vs - vu) - kt * (zu - z_road)) / mu;

        //    return [ vs, d2zs_dt2, vu, d2zu_dt2 ];
        //};

        //double[] y0 = Zeros(4);
        //double[] tSpan = Linspace(0.0, 3.0, 400);

        //var sol = Ode45(quarterCarODE, y0, tSpan);

        //// Plot vehicle response
        //Figure(width: 850, height: 450);
        //Plot(sol.T, sol.Y[.., [0,2]], Linewidth: 2);
        //Title("Quarter-Car Suspension Dynamic Response");
        //Xlabel("Time (s)"); Ylabel("Displacement (m)");
        //Legend(["Cabin Chassis Displacement (zs)", "Wheel Hub Displacement (zu)"]);
        //GridOn();
        //SaveAs("suspension_response.png");
        //Console.WriteLine("[Solved] Quarter-car suspension simulation complete.");
    }
    {
        //// Grid and domain discretization
        //int nx = 60, ny = 20;
        //double Lx = 3.0, Ly = 1.0;
        //double dx = Lx / nx; // 0.025 m
        //double dy = Ly / ny; // 0.025 m
        //double h2 = dx * dx;

        //// Stable physical parameters
        //double dt = 0.00002;  // Small time-step satisfying the CFL condition
        //double nu = 1.0e-3;   // Effective laminar viscosity for grid scale stability
        //double rho = 1.225;   // Air density (kg/m^3)
        //double uInlet = 5.0;  // Inlet velocity (m/s)

        //// State fields (node dimension: (nx + 1) x (ny + 1))
        //Matrix u = Zeros(nx + 1, ny + 1);
        //Matrix v = Zeros(nx + 1, ny + 1);
        //Matrix p = Zeros(nx + 1, ny + 1);

        //// Open-range full domain initialization
        //u[.., ..] = uInlet;

        //// Coordinate generation for declarative geometry
        //var (X, Y) = Meshgrid(Linspace(0.0, Lx, nx + 1), Linspace(0.0, Ly, ny + 1));

        //// Geometry Mask via SepalSolver.Logical
        //Logical chassis = (X >= 0.6) & (X <= 1.4) & (Y >= 0.125) & (Y <= 0.50);
        //Logical slant = (X > 1.4) & (X <= 1.75) & (Y >= 0.125) & (Y <= (0.50 - 0.714 * (X - 1.4)));
        //Logical solidMask = chassis | slant;

        //// Precomputed static interior stencils
        //var center = (1..nx, 1..ny);
        //var east = (2..(nx + 1), 1..ny);
        //var west = (0..(nx - 1), 1..ny);
        //var north = (1..nx, 2..(ny + 1));
        //var south = (1..nx, 0..(ny - 1));

        //int steps = 50;
        //for (int step = 0; step < steps; step++)
        //{
        //    // 1. Stable Upwind Convective Advection
        //    // For positive u and v: backward difference ensures numerical stability
        //    Matrix u_adv = u[center].Times((u[center] - u[west]) / dx)
        //                 + v[center].Times((u[center] - u[south]) / dy);

        //    Matrix v_adv = u[center].Times((v[center] - v[west]) / dx)
        //                 + v[center].Times((v[center] - v[south]) / dy);

        //    // 2. Vectorized Viscous Diffusion
        //    Matrix u_diff = nu * (((u[east] - 2.0 * u[center] + u[west]) / (dx * dx))
        //                        + ((u[north] - 2.0 * u[center] + u[south]) / (dy * dy)));

        //    Matrix v_diff = nu * (((v[east] - 2.0 * v[center] + v[west]) / (dx * dx))
        //                        + ((v[north] - 2.0 * v[center] + v[south]) / (dy * dy)));

        //    Matrix uStar = u.Duplicate(), vStar = v.Duplicate();

        //    uStar[center] = u[center] + dt * (-u_adv + u_diff);
        //    vStar[center] = v[center] + dt * (-v_adv + v_diff);

        //    // Enforce intermediate boundaries on the body
        //    uStar[solidMask] = 0.0; vStar[solidMask] = 0.0;

        //    // 3. Divergence of Intermediate Velocity
        //    Matrix divStar = ((uStar[east] - uStar[west]) / (2.0 * dx))
        //                   + ((vStar[north] - vStar[south]) / (2.0 * dy));

        //    // 4. Pressure-Poisson Relaxation (Guaranteed Convergence)
        //    for (int it = 0; it < 15; it++)
        //    {
        //        p[center] = 0.25 * (p[east] + p[west] + p[north] + p[south] - (rho / dt) * divStar * h2);

        //        // Perimeter Pressure Boundary Conditions
        //        p[0, ..] = p[1, ..];    // Upstream Neumann
        //        p[^1, ..] = 0.0;        // Downstream Dirichlet (atmospheric)
        //        p[.., 0] = p[.., 1];    // Floor Neumann
        //        p[.., ^1] = p[.., ^2];  // Ceiling Neumann

        //        // Ground solid obstacle interior pressure
        //        p[solidMask] = 0.0;
        //    }

        //    // 5. Velocity Correction Step
        //    u[center] = uStar[center] - (dt / (2.0 * rho * dx)) * (p[east] - p[west]);
        //    v[center] = vStar[center] - (dt / (2.0 * rho * dy)) * (p[north] - p[south]);

        //    // 6. Solid Obstacle No-Slip BCs
        //    u[solidMask] = 0.0; v[solidMask] = 0.0;

        //    // Domain Far-Field BCs
        //    u[0, ..] = uInlet; u[^1, ..] = u[^2, ..];
        //    v[0, ..] = 0.0; v[^1, ..] = v[^2, ..];

        //    // Floor and Ceiling Impermeability
        //    v[.., 0] = 0.0; v[.., ^1] = 0.0;
        //}


        //VectorField(X, Y, u, v);
        ////// Export high-resolution flow visualization
        ////Figure(width: 950, height: 420);
        ////Contour(u, title: "Ahmed Body Rear Slant Flow Separation & Wake Deficit");
        ////VectorField(u, v, stride: 3, scale: 0.75);
        //SaveAs("ahmed_body_flow.png");
        //Console.WriteLine("[Solved] Ahmed Body wake simulation completed successfully.");
    }
    {
        //double[] dydt(double t, double[] y) => [y[1], -y[0] + Cos(t)];
        //double[] y0 = [0.0, 0.0];
        //double[] tspan = [0, 20];
        //(ColVec T, Matrix Y) = Ode45(dydt, y0, tspan);
        //Plot(T, Y, Linewidth: 2);
        //Legend(["y", "y'"], UpperLeft, 20, Latex);
        //TickLabelIntepreter(Latex);
        //Title("Forced Oscillator");
        //SaveAs("HigherOrder_Forced.png");
    }
    {
        double L1 = 1.0, L2 = 1.0, m1 = 1.0, m2 = 1.0, g = 9.81;
        ColVec dydt(double t, ColVec y)
        {
            double t1 = y[0], w1 = y[1], t2 = y[2], w2 = y[3], d = t1 - t2;
            double den = 2 * m1 + m2 - m2 * Cos(2 * d);
            double a1 = (-g * (2 * m1 + m2) * Sin(t1) - m2 * g * Sin(t1 - 2 * t2)
                         - 2 * Sin(d) * m2 * (w2 * w2 * L2 + w1 * w1 * L1 * Cos(d)))
                        / (L1 * den);
            double a2 = (2 * Sin(d) * (w1 * w1 * L1 * (m1 + m2)
                         + g * (m1 + m2) * Cos(t1) + w2 * w2 * L2 * m2 * Cos(d)))
                        / (L2 * den);
            double[] dy = [w1, a1, w2, a2];
            return dy;
        }
        // 120 degrees and -10 degrees, released from rest
        double[] y0 = [120 * pi / 180, 0, -10 * pi / 180, 0];
        ColVec yn = y0; double tn = 0, dt = 0.03;
        HoldOn();
        var Wall = Rectangle([-1, 3, 2, 0.2], 0.2);
        Wall.FillColor = [0.8, 0.8, 0.8];
        double x1 = L1 * Sin(yn[0]), y1 = 3 - L1 * Cos(yn[0]),
               x2 = x1 + L2 * Sin(yn[2]), y2 = y1 - L2 * Cos(yn[2]);
        var Line = Plot([0, x1, x2], [3, y1, y2], "k", 3);
        var B1 = Scatter(x1, y1, "for", Markersize: 30);
        var B2 = Scatter(x2, y2, "fob", Markersize: 30);
        HoldOff();
        Axis([-2, 2, 0, 4]);
        AxisEqual();
        SaveAs("doubleP.png");
        byte[] AnimFun(int i)
        {
            yn = rk4(dydt, tn, yn, dt);
            tn += dt;
            x1 = L1 * Sin(yn[0]); y1 = 3 - L1 * Cos(yn[0]);
            x2 = x1 + L2 * Sin(yn[2]); y2 = y1 - L2 * Cos(yn[2]);
            B1.Xdata = x1; B1.Ydata = y1;
            B2.Xdata = x2; B2.Ydata = y2;
            Line.Xdata = new double[] { 0, x1, x2 };
            Line.Ydata = new double[] { 3, y1, y2 };
            return GetFrame();
        }
        AnimationMaker(AnimFun, "doublePendulum.gif", 30, 400);
        CloseFig();
    }
    {
        //ColVec m = new double[] { 1, 2, 3, 4, 5, 6, 7 }, x, y, T;
        //Matrix dx, dy, invr3, Y;
        //ColVec pleiades(double t, ColVec q)
        //{
        //    x = q[0..7]; dx = x.T - x; y = q[7..14]; dy = y.T - y;
        //    invr3 = Hypot(dx, dy).Pow(-3); invr3[(..).Step(8)] = 0;
        //    return Vcart(q[14..], invr3.Times(dx) * m, invr3.Times(dy) * m);
        //}
        //double[] init = [3, 3, -1, -3, 2, -2, 2, 3, -3, 2, 0, 0, -4, 4,
        //         0, 0, 0, 0, 0, 1.75, -1.5, 0, 0, 0, -1.25, 1, 0, 0];
        //double[] tspan = Linspace(0, 15, 151);
        //var opts = Odeset(AbsTol: 1e-15, RelTol: 1e-13);
        //Figure(600, 500);
        //(T, Y, _) = Ode89(pleiades, init, tspan, opts);
        //Plot(Y[.., 0..7], Y[.., 7..14], ":"); HoldOn();
        //ScatterHandle[] Stars = [..Enumerable.Range(0,7).Select(j =>
        //            Scatter(Y[0, j], Y[0, j + 7], "fo", 20))];
        //HoldOff();
        //byte[] Animfun(int i)
        //{
        //    for (int j = 0; j < 7; j++)
        //    { Stars[j].Xdata = Y[i, j]; Stars[j].Ydata = Y[i, j + 7]; }
        //    return GetFrame();
        //}
        //AnimationMaker(Animfun, "Position-of-Pleiades-Stars-Ode89.gif", 10, 151);
        //CloseFig();
    }
    {
        //int n = 5; double G = 1.0, starMass = 200, bodyMass = 0.05, spread = 3.0;
        //double[] masses = [starMass, .. Enumerable.Repeat(bodyMass, n)];
        //Indexer idx = 0..4; double massratio = bodyMass / starMass, maxR = 0;
        //ColVec InitialConditions(int n, double G, double starMass, double spread)
        //{
        //    int N = n + 1; ColVec y0 = new double[4 * N];
        //    for (int i = 1; i <= n; i++)
        //    {
        //        double r = spread * (0.2 + 0.8 * ((double)i / n));
        //        double theta = rgn.NextDouble() * 2.0 * pi, 
        //            ecc = 0.1+0.8* rgn.NextDouble();
        //        double x = r * Cos(theta), y = r * Sin(theta);
        //        double v = Sqrt(G* starMass *(1.0 + ecc) / r);
        //        double vx = -v * Sin(theta), vy = v * Cos(theta);
        //        y0[4 * i + idx] = new([x, y, vx, vy]);
        //        y0[2] -= massratio * vx; y0[3] -= massratio * vy;
        //        double ra = r * (1.0 + ecc) / (1.0 - ecc);
        //        maxR = Max(maxR, ra); 
        //    }
        //    return y0;
        //}

        //ColVec f(double t, ColVec q)
        //{
        //    int N = masses.Length;
        //    ColVec dq = Zeros(q.Numel);
        //    dq[(0..).Step(4)] = q[(2..).Step(4)];
        //    dq[(1..).Step(4)] = q[(3..).Step(4)];
        //    for (int i = 0; i < N; i++)
        //    {
        //        for (int j = i + 1; j < N; j++)
        //        {
        //            double dx = q[4 * j] - q[4 * i],
        //                   dy = q[4 * j + 1] - q[4 * i + 1];
        //            double inv = G / Pow(dx * dx + dy * dy, 1.5);
        //            dq[4 * i + 2] += inv * masses[j] * dx;
        //            dq[4 * i + 3] += inv * masses[j] * dy;
        //            dq[4 * j + 2] -= inv * masses[i] * dx;
        //            dq[4 * j + 3] -= inv * masses[i] * dy;
        //        }
        //    }
        //    return dq;
        //}

        //// Circular orbits, then the momentum removed so nothing drifts away
        //ColVec Y = InitialConditions(n, G, starMass, spread); maxR *= 0.7; 

        //Figure(800, 800);
        //var myPlot = GetCurrentAxis(); SetDarkTheme(myPlot);
        //Title("Five bodies around a star"); Xlabel("x"); Ylabel("y");

        //var Sun = Scatter(Y[0], Y[1], "foy", 40); HoldOn(); GridOn();
        //ScatterHandle[] Planets = [..Enumerable.Range(1,n).Select(j =>
        //    Scatter(Y[4*j], Y[4*j+1], "fo", 15))];
        //Axis([-maxR, maxR, -maxR, maxR]); HoldOff();

        //byte[] Animfun(int i)
        //{
        //    Y = rk4(f, 0, Y, 0.03);
        //    Sun.Xdata = Y[0]; Sun.Ydata = Y[1];
        //    for (int j = 1; j <= n; j++)
        //    {
        //        Planets[j - 1].Xdata = Y[4 * j + 0];
        //        Planets[j - 1].Ydata = Y[4 * j + 1];
        //    }
        //    return GetFrame();
        //}
        //AnimationMaker(Animfun, "N-Panet_Solar_System.gif", 30, 901);
        //CloseFig();
    }
    {
        //HoldOn();
        //var Wall = Rectangle([-0.5, -1.5, 0.5, 3], 0.2);
        //Wall.FillColor = [0.8, 0.8, 0.8];
        //var Block = Rectangle([5, -1, 2, 2], 0.2);
        //Block.FillColor = [0, 0.2, 1];
        //ColVec x = Linspace(0, 5, 21),
        //    y = 0.5 * Sin(2 * pi * x);
        //y[1] = 0; y[^2] = 0;
        //var Spring = Plot(x, y, "k", 5);
        //Axis([-2, 8, -2, 2]);
        //AxisOff(); AxisEqual(); HoldOff();
        //double tn = 0, dt = 0.03;
        //ColVec xn = Zeros(2); xn[0] = Block.X - 3;
        //ColVec Dynamic(double t, ColVec x) =>
        //    new double[] { x[1], -10 * x[0] };
        //byte[] AnimFunc(int i)
        //{
        //    xn = rk4(Dynamic, tn, xn, dt); tn += dt;
        //    Block.X = xn[0] + 3; Spring.Xdata = x * Block.X / 5;
        //    return GetFrame(500, 300);
        //}
        //AnimationMaker(AnimFunc, "Vibration.gif", 30, 130);
        //CloseFig();
    }
    {
        // Damping Systems
        double stiffness = 2.5, damping = 0.2, mass = 1.0, k = stiffness / mass,
            c = damping / mass, t = 0, dt = 1.0 / 15;
        ColVec Dynamic(ColVec y) => new double[] { y[1], -(k * y[0] + c * y[1]) / mass };
        ColVec Evolve(ColVec y, double t) => rk4((t, y) => Dynamic(y), t, y, dt);
        double[] y0 = [1.5, 0]; ColVec y = y0;

        HoldOn();
        var rec = Rectangle([-4, -7, 3, 7], 0.5); rec.FillColor = [0.2, 0.2, 0.2];
        rec = Rectangle([-0.5, -3.5, 1, 8.5], 0.1); rec.FillColor = [0.7, 0.7, 0.7];
        rec = Rectangle([-1, -4, 2, 1], 1); rec.FillColor = [0.0, 0.0, 0.0];
        var body = Rectangle([-0.9, y[0] - 0.5, 1.8, 3], 0.2); body.FillColor = [0.0, 0.0, 0.0];
        var Marker = Fill([1.5, 1.5, 2], [2.2, 2.8, 2.5], "r");
        ColVec my = Marker.Ydata - y[0], z = Linspace(-3, 1, 321),
            w = ((z + 3) * 4 * pi) % (2 * pi), x = 0.7 * Sin(w);
        x[0.75 * pi < w & w < 1.25 * pi] = double.NaN;
        var Spring = Plot(x, z, "k", 5);
        Plot([1.5, 14], [1, 1], "k");
        Plot([2, 2], [-2, 4], "k");
        var plt = Plot([2], [2.5], "r", 3);
        Axis([-5, 15, -8, 6]);
        HoldOff(); AxisOff();

        byte[] AnimFunc(int i)
        {
            y = Evolve(y, t); t += dt;
            body.Y = y[0] - 0.5;
            Spring.Ydata = Linspace(-3, y[0] - 0.5, 321);
            Marker.Ydata = my + y[0];
            plt.Xdata = Vcart(2, plt.Xdata + 0.02);
            plt.Ydata = Vcart(y[0] + 1, plt.Ydata);
            return GetFrame(800, 560);
        }
        AnimationMaker(AnimFunc, "Damper-Simulation.gif", 30, 200);
        CloseFig();
    }
    {
        //// Define polynomial coefficients: f(x) = x^4 - 3x^3 - x^2 + 3x
        //double[] p = [1.0, -3.0, -1.0, 3.0, 0.0];
        //int N = p.Length;

        //// 1. Calculate polynomial roots
        //Complex[] roots = Roots(p);
        //Console.WriteLine("Computed Roots of Polynomial:");
        //for (int i = 0; i < N - 1; i++)
        //{
        //    Console.WriteLine($"  Root {i + 1}: {roots[i].Real:F4}");
        //}
        //ColVec realxroots = [.. roots.Select(r => r.Real)];
        //ColVec realyroots = Zeros(N - 1);

        //// 2. Evaluate polynomial over a smooth domain
        //ColVec x = Linspace(-1.5, 3.5, 400);
        //ColVec y = Arrayfun(x => Polyval(p, x), x);

        //// 3. Visualize curve and highlight zero-axis
        //Scatter(realxroots, realyroots, "for", 15); HoldOn();
        //Plot(x, y, "b", 5); Hline(0); HoldOff();
        //Title("Polynomial Function f(x) = x^4 - 3x^3 - x^2 + 3x");
        //Xlabel("x"); Ylabel("f(x)"); GridOn();
        //SaveAs("Polynomial.png");
    }
    {
        //Func<double, double> J0, J1;
        //J0 = (x) => BesselJ(0, x); J1 = (x) => BesselJ(1, x);
        //double BottomInfiniteActingRadial_Wd(double tD, double hD)
        //{
        //    if (tD == 0) return 0;
        //    Func<double, double> lapW = s =>
        //    {
        //        double s3 = s * s * s;
        //        Func<double, double> Intfun = x =>
        //        {
        //            double fac = Pow(J1(x) / x, 2), am = 0, am2, x2 = x * x;
        //            double fun = 1/Tanh(hD * x) / s - x / hD / (x2 * (s + x2));
        //            double error = 1; int m = 0;
        //            for (m = 1; m < 10000; m++)
        //            {
        //                am = m * pi / hD; am2 = am * am;
        //                error = 2 * x / hD / ((x2 + am2) * (s + x2 + am2));
        //                fun -= error;
        //                if (error < 1e-9) break;
        //            }
        //            return fac * fun;
        //        };
        //        return 1 / (4 * s3 * hD * Integral(Intfun, 0, inf));
        //    };
        //    return NiLaplace(lapW, tD);
        //}
        //Indexer Td = 1..21;
        //double[] zD = [0.05, 0.1, 0.3, 0.5, 0.7, 0.9, 1.0]; string[] wi;
        //for (int i = 0; i < Td.Numel; i++)
        //{
        //    double td = Td[i]*0.1;
        //    wi = [..zD.Select(z => string.Format("{0,8:F4}", BottomInfiniteActingRadial_Wd(td, z)))];
        //    Console.WriteLine($"|  {string.Format("{0,4:F1}", td)}  | {string.Join(' ', wi)}");
        //}
    }
    {
        ConsoleApp1.TrainingFiles.WaterInfluxPublication.Run();
    }
    {
        // =========================================================================
        // STAGE 1: GLOBAL SIMULATION PARAMETERS & FIELD CHARACTERISTICS
        // =========================================================================

        // Set root project repository path for exporting tracking diagnostics/GIFs
        //folderpath = "C:\\Users\\lateef.a.kareem\\Documents\\GitHub\\ReservoirSimulation\\";

        // Nblocks: Spatial discretization grid cells
        // L: Maximum block boundary index for flow limits
        // M: Total number of discrete primary variables tracking
        // the porous media blocks (2 variables * 25 blocks)
        // Nwells: Count of source/sink boundaries active in the system
        int Nblocks = 25, L = Nblocks - 1, M = 2 * Nblocks, Nwells = 2;

        // Thermodynamic properties, initial pressures (psi),
        // initial fluid saturation baselines,
        // residual saturation limits (Sw_r, So_r),
        // and baseline phase viscosities (cp)
        double Pinit = 3000, Sinit = 0.2, Sw_r = 0.10, So_r = 0.15,
               μw0 = 5.005, μo0 = 2, kro0 = 1.0, krw0 = 0.30, Pe = 2,
               co = 2e-5, cw = 4e-6, cr = 1e-5, bo = 2e-5, bw = 4e-10,
               Bw0 = 1.005, Bo0 = 1.4, no = 2.5, nw = 3;

        // Well operational specifications using named tuples:
        // constraints, metrics, and grid block locations
        var Producer =
            (MinPressure: 1500.0, ProdRate: 0.0,
            OilRate: 0.0, WaterRate: 0.0, Index: 0);
        var Injector =
            (MaxPressure: 4500.0, InjRate: 0.0,
            OilRate: 0.0, WaterRate: 0.0, Index: 24);

        // =========================================================================
        // STAGE 2: DATA STRUCTURE PACKING & UNPACKING (VECTOR TO PHYSICAL FIELDS)
        // =========================================================================

        // Unpacks a monolithic 1D solver array back into distinct,
        // physically meaningful array fields
        (double[], double[], double[], double[]) Unpack(ColVec x)
        {
            int indx = 0;
            double[] Po = Zeros(Nblocks), Sw = Zeros(Nblocks),
                     Pwells = Zeros(Nwells), Qwells = Zeros(Nwells);

            // Extract interleaved cell variables: [Po_0, Sw_0, Po_1, Sw_1, ...]
            for (int i = 0; i < Nblocks; i++)
            {
                // Extract Oil Pressure
                Po[i] = x[indx++];
                // Extract Water Saturation
                Sw[i] = x[indx++];
            }

            // Extract interleaved well variables: [Pwf_0, Q_0, Pwf_1, Q_1, ...]
            for (int i = 0; i < Nwells; i++)
            {
                // Extract Well Bottomhole Pressure (BHP)
                Pwells[i] = x[indx++];
                // Extract Total Well Volumetric Flow Rate
                Qwells[i] = x[indx++];
            }
            return (Po, Sw, Pwells, Qwells);
        }

        // Packs separate grid-block and well residuals into a single
        // consolidated vector for Fsolve
        double[] Pack(double[] Ro, double[] Rw, double[] Rwells, double[] Rcontrol)
        {
            int indx = 0;
            double[] R_total = Zeros(M + 2 * Nwells);

            // Map conservation equations sequentially to match variable indexing
            for (int i = 0; i < Nblocks; i++)
            {
                // Oil mass conservation residual
                R_total[indx++] = Ro[i];
                // Water mass conservation residual
                R_total[indx++] = Rw[i];
            }
            for (int i = 0; i < Nwells; i++)
            {
                // Wellbore mass balance residual
                R_total[indx++] = Rwells[i];
                // Well operating constraint/control residual
                R_total[indx++] = Rcontrol[i];
            }
            return R_total;
        }

        // =========================================================================
        // STAGE 3: CONSTITUTIVE EQUATIONS & PETROPHYSICAL RELATIONS
        // =========================================================================

        // Normalized and effective water saturations used to
        // calculate relative permeabilities and capillary pressures
        double Sws(double Sw) => (Sw - Sw_r) / (1 - Sw_r);
        double Swe(double Sw) => (Sw - Sw_r) / (1 - Sw_r - So_r);

        // Capillary Pressure relationships (Drainage vs Imbibition curves)
        double Pc_D(double Sw) => Pe * Pow(Sws(Sw), -0.5);
        double Pc_I(double Sw) => Pe * (Pow(Swe(Sw), -0.5) - 1);

        // Formation Volume Factors (B-factors) modeling fluid compressibility
        double Bo(double Po) => Bo0 * Exp(co * (1500 - Po));
        double Bw(double Pw) => Bw0 * Exp(cw * (2500 - Pw));

        // Pressure-dependent dynamic fluid viscosities
        double μo(double Po) => μo0 * Exp(bo * (Po - 1500));
        double μw(double Pw) => μw0 * Exp(bw * (Pw - 2500));

        // Modified Corey Brooks models evaluating relative permeability curves
        double Krw(double Sw) => krw0 * Pow(Swe(Sw), nw);
        double Kro(double So) => kro0 * Pow(1 - Swe(1 - So), no);

        // Inter-block transmissibility calculation using the
        // harmonic mean of raw cell permeabilities
        double Harmmean(double x1, double x2) => 2 / (1 / x1 + 1 / x2);

        // Unit conversion coefficients for oilfield standard parameters
        // =================================================================
        // Transmissibility conversion factor (Darcy to Field Units)
        double alpha = 1.127e-3;
        // Geometric productivity factor conversion for radial well inflows
        double alpha_well = alpha * 2 * pi;
        // Reservoir volume factor (Cubic feet to Stock Tank Barrels)
        double beta = 5.615;

        // Spatial dimensions (ft), block pore volume (STB),
        // and well radius parameters
        double dt, Dx = 200, Dy = 1000, Dz = 20, Ax = Dy * Dz,
               V = Dx * Dy * Dz / beta, rw = 0.5, re, WI, WIw, WIo;

        // Heterogeneous field instantiation using a
        // normal distribution for porosity and permeability
        // Localized Porosity array
        double[] Phi = Randn(Nblocks, 0.2, 0.01);
        // Localized Permeability array (md)
        double[] K = Randn(Nblocks, 900.0, 300.0);

        // Arrays storing baseline values at historical time level (n)
        double[] Po_n, Sw_n, Pwells_n, Qwells_n, Pw_n, So_n;
        // Tracks operational control mode for each well
        // (True = Rate, False = Pressure)
        bool[] RateControl = [true, true];

        // =========================================================================
        // STAGE 4: NONLINEAR RESIDUAL FORMULATION (MASS CONSERVATION & WELL EQUATIONS)
        // =========================================================================
        ColVec Residual(ColVec xnp1)
        {
            double Po_up, Pw_up, So_up, Sw_up, Tr, Tw, To;

            // Unpack current iteration guess variables for evaluation
            var (Po_np1, Sw_np1, Pwells_np1, Qwells_np1) = Unpack(xnp1);

            // Calculate dependent properties using
            // capillary pressure and saturation definitions
            double[] Pw_np1 = [.. Po_np1.Zip(Sw_np1, (po, sw) => po - Pc_I(sw))],
                     So_np1 = [.. Sw_np1.Select(sw => 1 - sw)];

            double[] Rw = Zeros(Nblocks), Ro = Zeros(Nblocks),
                     Rwells = Zeros(Nwells), Rcontrol = Zeros(Nwells);

            // Grid block mass balance accumulation loop
            for (int i = 0; i < Nblocks; i++)
            {
                // Inter-block inter-flux flux logic (Left neighbor interaction)
                if (i > 0)
                {
                    Tr = alpha * Ax * Harmmean(K[i - 1], K[i]);

                    // Single-point upstream weighting for water phase stability
                    (Pw_up, Sw_up) = Pw_np1[i - 1] > Pw_np1[i] ?
                        (Pw_np1[i - 1], Sw_np1[i - 1]) : (Pw_np1[i], Sw_np1[i]);
                    Tw = Tr * Krw(Sw_up) / (μw(Pw_up) * Bw(Pw_up));
                    Rw[i] += Tw * (Pw_np1[i - 1] - Pw_np1[i]) * dt / Dx;

                    // Single-point upstream weighting for oil phase stability
                    (Po_up, So_up) = Po_np1[i - 1] > Po_np1[i] ?
                        (Po_np1[i - 1], So_np1[i - 1]) : (Po_np1[i], So_np1[i]);
                    To = Tr * Kro(So_up) / (μo(Po_up) * Bo(Po_up));
                    Ro[i] += To * (Po_np1[i - 1] - Po_np1[i]) * dt / Dx;
                }

                // Inter-block inter-flux flux logic (Right neighbor interaction)
                if (i < L)
                {
                    Tr = alpha * Ax * Harmmean(K[i], K[i + 1]);

                    // Single-point upstream weighting for water phase stability
                    (Pw_up, Sw_up) = Pw_np1[i + 1] > Pw_np1[i] ?
                        (Pw_np1[i + 1], Sw_np1[i + 1]) : (Pw_np1[i], Sw_np1[i]);
                    Tw = Tr * Krw(Sw_up) / (μw(Pw_up) * Bw(Pw_up));
                    Rw[i] += Tw * (Pw_np1[i + 1] - Pw_np1[i]) * dt / Dx;

                    // Single-point upstream weighting for oil phase stability
                    (Po_up, So_up) = Po_np1[i + 1] > Po_np1[i] ?
                        (Po_np1[i + 1], So_np1[i + 1]) : (Po_np1[i], So_np1[i]);
                    To = Tr * Kro(So_up) / (μo(Po_up) * Bo(Po_up));
                    Ro[i] += To * (Po_np1[i + 1] - Po_np1[i]) * dt / Dx;
                }

                // Time accumulation terms (implicit backward Euler method)
                Rw[i] -= V * Phi[i] * (Sw_np1[i] / Bw(Pw_np1[i]) - Sw_n[i] / Bw(Pw_n[i]));
                Ro[i] -= V * Phi[i] * (So_np1[i] / Bo(Po_np1[i]) - So_n[i] / Bo(Po_n[i]));
            }

            // Peaceman radius calculation for an isolated wellbore
            re = 0.14 * Hypot(Dx, Dy);
            int idx;

            // --- Well Formulation: Producer Section ---
            Rwells[0] += Qwells_np1[0];
            idx = Producer.Index;
            // Base Well Index calculation
            WI = alpha_well * K[idx] * Dz / Log(re / rw);
            // Water mobility at well
            WIw = WI * Krw(Sw_np1[idx]) / (μw(Pw_np1[idx]) * Bw(Pw_np1[idx]));
            // Oil mobility at well
            WIo = WI * Kro(So_np1[idx]) / (μo(Po_np1[idx]) * Bo(Po_np1[idx]));
            // Calculate phase flow rates using the wellbore
            // pressure and connected grid cell properties
            Producer.WaterRate = (Pwells_np1[0] - Pw_np1[Producer.Index]) * WIw;
            Producer.OilRate = (Pwells_np1[0] - Po_np1[Producer.Index]) * WIo;
            // Inject sink terms directly back into the connected grid cell
            Rw[Producer.Index] += Producer.WaterRate * dt;
            Ro[Producer.Index] += Producer.OilRate * dt;
            // Well balance check
            Rwells[0] -= Producer.WaterRate + Producer.OilRate;
            // Evaluate dynamic constraint swapping logic
            // (Switch between Target Rate vs Minimum Allowed BHP)
            Rcontrol[0] = RateControl[0] ?
                Qwells_np1[0] - Producer.ProdRate : Pwells_np1[0] - Producer.MinPressure;

            // --- Well Formulation: Injector Section ---
            Rwells[1] += Qwells_np1[1];
            idx = Injector.Index;
            // Base Well Index calculation
            WI = alpha_well * K[idx] * Dz / Log(re / rw);
            // Injecting pure water phase
            WIw = WI * krw0 / (μw(Pw_np1[idx]) * Bw(Pw_np1[idx]));
            // Calculate injection rate using the
            // wellbore pressure and connected grid cell properties
            Injector.WaterRate = (Pwells_np1[1] - Pw_np1[idx]) * WIw;
            // Inject source terms directly back into the connected grid cell
            Rw[idx] += Injector.WaterRate * dt;
            // Well balance check
            Rwells[1] -= Injector.WaterRate;
            // Evaluate dynamic constraint swapping logic
            // (Switch between Target Rate vs Maximum Allowed BHP)
            Rcontrol[1] = RateControl[1] ?
                Qwells_np1[1] - Injector.InjRate : Pwells_np1[1] - Injector.MaxPressure;

            // Consolidate values back into a single vector for solver optimization loops
            return Pack(Ro, Rw, Rwells, Rcontrol);
        }

        // Mathematical mapping and linear interpolation helper utilities
        double betweenab(double a, double b, double f) => a + f * (b - a);
        double interps(List<double> X, List<double> Y, double x)
        {
            int i = X.FindIndex(xi => xi > x);
            double f = (x - X[i - 1]) / (X[i] - X[i - 1]);
            return betweenab(Y[i - 1], Y[i], f);
        }
        double[] interpa(List<double> X, List<double[]> Y, double x)
        {
            int i = X.FindIndex(xi => xi > x);
            double f = (x - X[i - 1]) / (X[i] - X[i - 1]);
            return [.. Y[i - 1].Zip(Y[i], (a, b) => betweenab(a, b, f))];
        }

        // chunk writer utility for formatted console output of array values
        string Write(double[] data)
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
        double EndTime = 10000; // Target simulation duration limit (days)
        double delt = EndTime / 300; // Time steps for reporting intervals

        // Sensitivity loop testing performance metrics across varying injection-production rates
        for (int rate = 200; rate <= 500; rate += 100)
        {
            dt = 0.01; // Reset to a safe initial time step value

            // Initialize state vectors for a new sensitivity run
            Po_n = Repmat(Pinit, Nblocks); Sw_n = Repmat(Sinit, Nblocks);
            Pwells_n = Repmat(Pinit, Nwells); Qwells_n = Zeros(Nwells);
            Pw_n = [.. Po_n.Zip(Sw_n, (po, sw) => po - Pc_I(sw))];
            So_n = [.. Sw_n.Select(sw => 1 - sw)];

            // Initialize historical data tracking containers for plotting and reporting
            List<double[]> P = [Po_n], S = [Sw_n];
            List<double> Time = [0.0], WaterCut = [0.0], SweepEff = [0.0],
                ProdRate = [Qwells_n[0]], InjRate = [Qwells_n[1]],
                ProdPwf = [Pwells_n[0]], InjPwf = [Pwells_n[1]];

            // Define specific production/injection targets for this scenario run
            Producer.ProdRate = -rate;
            Injector.InjRate = rate;

            // Initialize Plot Subplots for Real-Time Visual Feedback Diagnostics
            Subplot(7, 4, [0, 1, 4, 5]);
            var Pbhp = Plot([0], [0], "r", 2);
            Axis([0, EndTime, 0, Injector.MaxPressure * 1.1]);
            Title("Producer BHP");

            Subplot(7, 4, [8, 9, 12, 13]);
            var Prate = Plot([0], [0], "r", 2);
            Axis([0, EndTime, 0, Producer.ProdRate * 1.1]);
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

            // Spatial Profile Schematic setup for the moving Water Saturation Front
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

            // Package the initial state vector and configure the nonlinear solver options
            double[] xs = Pack(Po_n, Sw_n, Pwells_n, Qwells_n), xn;
            var opts = SolverSet(MaxIter: 10, AbsTol: 1e-6);

            Console.WriteLine($"""
                    ======================================================================
                               Starting simulation for Rate = {rate} STB/day

                    Time: 
                    {0:F2} days

                    Producer BHP: 
                    {Pinit:F2} psi

                    Injector BHP: 
                    {Pinit:F2} psi
                    
                    Pressure: 
                    {Write(Po_n)}
                    
                    Saturation:
                    {Write(Sw_n)}



                    """);

            // =========================================================================
            // STAGE 6: CORE TIME-STEPPING INTERACTION LOOP (NEWTON RAPHSON + CONTROLS)
            // =========================================================================
            double[] displaytimes = Linspace(0, EndTime, 21);
            double printtime = 0;
            while (Time.Last() < EndTime)
            {
                if (displaytimes.Any(t =>
                (Time.Last() - t) * (Time.Last() + dt - t) < 0))
                {
                    opts.Display = true;
                    printtime = Array.Find(displaytimes,
                        t => (Time.Last() - t) * (Time.Last() + dt - t) < 0);
                }
                else
                {
                    opts.Display = false;
                }
                if (opts.Display)
                    Console.WriteLine($"""


                    Time: 
                    {printtime:F2} days
                    """);

                // Call the Newton-Raphson nonlinear solver to
                // find the next state solution
                xn = [.. Fsolve(Residual, xs, opts)];

                // Check convergence. If non-converged,
                // chop the time step (time-step cuts) and retry.
                if (!opts.ans.IsConverged)
                {
                    dt = 0.5 * dt;
                    Console.WriteLine("""
                                ================================================
                                           Rejected (Non-Convergence)
                                ================================================
                                """);
                    continue;
                }

                // Unpack solution values to evaluate operational constraint validations
                var (Po_s, Sw_s, Pwells_s, Qwells_s) = Unpack(xn);

                // Validate Producer constraints:
                // switch to BHP control if pressure falls below minimum limits
                if (Pwells_s[0] < Producer.MinPressure)
                {
                    RateControl[0] = Pwells_s[0] > Producer.MinPressure;
                    Console.WriteLine("""
                                ================================================
                                      Rejected (Minimum Pressure Violated) 
                                ================================================
                                """);
                    continue;
                }
                // Validate Injector constraints:
                // switch to BHP control if pressure exceeds fracturing limits
                if (Pwells_s[1] > Injector.MaxPressure)
                {
                    RateControl[1] = Pwells_s[1] < Injector.MaxPressure;
                    Console.WriteLine("""
                                ================================================
                                      Rejected (Maximum Pressure Violated) 
                                ================================================
                                """);
                    continue;
                }

                // Accept the validated time step and update internal tracking states
                (Po_n, Sw_n, Pwells_n, Qwells_n) = (Po_s, Sw_s, Pwells_s, Qwells_s);
                Pw_n = [.. Po_n.Zip(Sw_n, (po, sw) => po - Pc_I(sw))];
                So_n = [.. Sw_n.Select(sw => 1 - sw)];

                // Log verified parameters to performance history arrays
                P.Add(Po_n); S.Add(Sw_n);
                ProdPwf.Add(Pwells_n[0]); InjPwf.Add(Pwells_n[1]);
                ProdRate.Add(Qwells_n[0]); InjRate.Add(Qwells_n[1]);
                WaterCut.Add(Producer.WaterRate * 100 / (Producer.WaterRate + Producer.OilRate));
                SweepEff.Add((Sw_n.Sum() / Nblocks - Sinit) * 100 / (1 - Sinit));
                Time.Add(Time.Last() + dt);

                // Adaptive Time-Stepping Logic:
                // scale dt up if convergence is fast, scale down if slow
                if (opts.ans.Iter < 4) dt = 1.25 * dt;
                if (opts.ans.Iter > 8) dt = 0.5 * dt;
                if (dt < 1e-5) throw new Exception("time step is too small");

                // Set current solution vector as the next time step initialization guess (xs)
                xs = [.. xn];


                if (opts.Display)
                {
                    Console.WriteLine($"""
                    Producer BHP: 
                    {interps(Time, ProdPwf, printtime):F2} psi

                    Injector BHP: 
                    {interps(Time, InjPwf, printtime):F2} psi
                    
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

            // Dynamic closure map function mapping raw state histories
            // directly onto figure frames
            byte[] Animfun(int i)
            {
                // Sync time dimensions to interpolation index targets
                Pbhp.Xdata = Vcart(Pbhp.Xdata, i * delt);
                Pbhp.Ydata = Vcart(Pbhp.Ydata, interps(Time, ProdPwf, i * delt));

                Prate.Xdata = Pbhp.Xdata;
                Prate.Ydata = Vcart(Prate.Ydata, interps(Time, ProdRate, i * delt));

                Pbsw.Xdata = Pbhp.Xdata;
                Pbsw.Ydata = Vcart(Pbsw.Ydata, interps(Time, WaterCut, i * delt));

                Ibhp.Xdata = Pbhp.Xdata;
                Ibhp.Ydata = Vcart(Ibhp.Ydata, interps(Time, InjPwf, i * delt));

                Irate.Xdata = Pbhp.Xdata;
                Irate.Ydata = Vcart(Irate.Ydata, interps(Time, InjRate, i * delt));

                Iswp.Xdata = Pbhp.Xdata;
                Iswp.Ydata = Vcart(Iswp.Ydata, interps(Time, SweepEff, i * delt));

                // Generate spatial mapping visualization showing fluid front changes over time
                Sw_n = interpa(Time, S, i * delt);
                yplot = [0, Sw_n.First(), .. Sw_n, Sw_n.Last(), 0];
                Water.Ydata = yplot;

                // Capture rendered visual asset frame dimensions
                return GetFrame(800, 1000);
            }

            // Compile and output the processed timeline visualization to an animated GIF
            Console.WriteLine(DateTime.Now);
            AnimationMaker(Animfun, $"1D_WaterFlooding_{rate}.gif", 30, 300);
            Console.WriteLine(DateTime.Now);

            // Clean up graphics devices to free memory hooks for the next loop run
            CloseFig();
        }
    }
    {
        //CloseFig();
        //HoldOn();
        //// Define canvas boundary coordinates
        //Axis([0, 105, 0, 75]);
        //AxisOff();
        //// Helper method to draw a rounded equipment block with title and subtext
        //void DrawComponentBox(double x, double y, double w, double h, string title, string sub1, string sub2, double[] fill, double[] border)
        //{
        //    var rect = Rectangle([x, y, w, h], Curvature: 0.18);
        //    rect.FillColor = fill;
        //    rect.LineColor = border;
        //    rect.LineWidth = 2;
        //    Text(x + 1.0, y + h * 0.70, title, 9.5f, "k");
        //    if (!string.IsNullOrEmpty(sub1))
        //        Text(x + 1.0, y + h * 0.42, sub1, 8.0f, "k");
        //    if (!string.IsNullOrEmpty(sub2))
        //        Text(x + 1.0, y + h * 0.16, sub2, 7.5f, "k");
        //}
        //// 1. Title Banner
        //Text(16, 71, "Production Gathering Network & Gas Lift Optimization Topology", 13.5f, "k");
        //// 2. Gas Lift Compressor Station (Top Left)
        //double[] compFill = [0.99, 0.94, 0.88]; // Soft peach/amber
        //double[] compLine = [0.85, 0.35, 0.12]; // Deep amber
        //DrawComponentBox(5, 58, 22, 9, "Gas Lift Compressor", "Qg_avail <= 6.0 MMscf/d", "High Pressure Supply", compFill, compLine);
        //// 3. Production Wells (Left Column)
        //double[] wellFill = [0.90, 0.95, 1.00]; // Soft technical blue
        //double[] wellLine = [0.12, 0.42, 0.75]; // Deep blue
        //double[] wellY = [44, 31, 18, 5];
        //string[] wellNames = ["Well 1 (Strong)", "Well 2 (Moderate)", "Well 3 (Weak)", "Well 4 (Deep)"];
        //string[] wellSub1 = ["WC: 10% | a: 2200", "WC: 35% | a: 1600", "WC: 60% | a: 1100", "WC: 25% | a: 1900"];
        //string[] wellSub2 = ["Opt Qg: High", "Opt Qg: Balanced", "Opt Qg: Throttled", "Opt Qg: Moderate"];
        //for (int i = 0; i < 4; i++)
        //{
        //    DrawComponentBox(5, wellY[i], 22, 8.5, wellNames[i], wellSub1[i], wellSub2[i], wellFill, wellLine);
        //    // Surface flowlines connecting each wellhead to the gathering manifold
        //    double startX = 27;
        //    double startY = wellY[i] + 4.25;
        //    double endX = 44;
        //    double endY = 18 + i * 5.5;
        //    Arrow([startX, startY], [endX, endY], ArrowHeadWidth: 7, ArrowLineWidth: 1.8,
        //          LineColor: [0.2, 0.25, 0.3], FillColor: [0.2, 0.25, 0.3]);
        //    Text(startX + 3.0, startY + 1.2, $"FL-{i + 1}", 7.5f, "k");
        //}
        //// Gas Lift Injection Loop: Header line from Compressor down to Wells
        //Plot([16, 16], [58, 4], "r--", Linewidth: 2);
        //for (int i = 0; i < 4; i++)
        //{
        //    Arrow([16, wellY[i] + 4.25], [5, wellY[i] + 4.25], ArrowHeadWidth: 6, ArrowLineWidth: 1.5,
        //          LineColor: [0.85, 0.35, 0.12], FillColor: [0.85, 0.35, 0.12]);
        //}
        //Text(17, 54, "Gas Lift Header", 8.0f, "r");
        //// 4. Gathering Manifold Node
        //double[] maniFill = [1.00, 0.96, 0.85]; // Soft cream
        //double[] maniLine = [0.82, 0.60, 0.15]; // Gold
        //var maniBox = Rectangle([44, 15, 8, 26], Curvature: 0.25);
        //maniBox.FillColor = maniFill;
        //maniBox.LineColor = maniLine;
        //maniBox.LineWidth = 2.2;
        //Text(44.8, 30, "Gathering", 9.0f, "k");
        //Text(44.8, 26, "Manifold", 9.0f, "k");
        //Text(44.8, 20, "Node (P_m)", 7.5f, "k");
        //// 5. Bulk Multiphase Trunkline to Separator
        //Arrow([52, 28], [63, 28], ArrowHeadWidth: 9, ArrowLineWidth: 3.0,
        //      LineColor: [0.1, 0.1, 0.1], FillColor: [0.1, 0.1, 0.1]);
        //Text(53.2, 30.5, "Bulk Fluid Q_L", 8.0f, "k");
        //Text(53.0, 25.5, "v_min <= v <= v_e", 7.0f, "k");
        //// 6. Central Processing Facility (CPF) / 3-Phase Separator
        //double[] cpfFill = [0.90, 0.96, 0.92]; // Mint green
        //double[] cpfLine = [0.15, 0.55, 0.25]; // Forest green
        //var cpfBox = Rectangle([63, 12, 22, 32], Curvature: 0.15);
        //cpfBox.FillColor = cpfFill;
        //cpfBox.LineColor = cpfLine;
        //cpfBox.LineWidth = 2.2;
        //Text(64.5, 39, "3-Phase Separator", 10.5f, "k");
        //Text(64.5, 35, "Central Facility (CPF)", 8.5f, "k");
        //Text(64.5, 27, "Capacity Limits:", 8.0f, "k");
        //Text(64.5, 23, "- Q_L <= 6200 STB/d", 7.5f, "k");
        //Text(64.5, 19, "- Q_w <= 2000 STB/d", 7.5f, "k");
        //Text(64.5, 15, "- Q_g Separation", 7.5f, "k");
        //// 7. Separator Outflow Streams
        //// (a) Gas Stream (Top)
        //Arrow([85, 38], [98, 48], ArrowHeadWidth: 8, ArrowLineWidth: 2.0,
        //      LineColor: [0.85, 0.35, 0.12], FillColor: [0.85, 0.35, 0.12]);
        //Text(87, 50, "Gas: Q_g -> Compressor", 8.5f, "r");
        //// Recycle line from separator gas back to compressor station
        //Plot([98, 98, 16], [48, 62.5, 62.5], "r:", Linewidth: 1);
        //// (b) Oil Stream (Middle)
        //Arrow([85, 28], [98, 28], ArrowHeadWidth: 8, ArrowLineWidth: 2.5,
        //      LineColor: [0.12, 0.55, 0.18], FillColor: [0.12, 0.55, 0.18]);
        //Text(87, 30.5, "Sales Oil: Maximize Q_o", 8.5f, "k");
        //// (c) Produced Water Stream (Bottom)
        //Arrow([85, 18], [98, 8], ArrowHeadWidth: 8, ArrowLineWidth: 2.0,
        //      LineColor: [0.12, 0.42, 0.75], FillColor: [0.12, 0.42, 0.75]);
        //Text(87, 10.5, "Water Disposal <= 2000 STB/d", 8.5f, "b");
        //// 8. Flow Assurance Footer Annotation
        //Text(20, 2, "Flow Assurance Rules: Drawdown Limit | Bubble Point p_wf >= p_b | Erosional Velocity (API 14E)", 8.2f, "k");
        //HoldOff();
        //SaveAs("Production_Network_Topology_Diagram.png");
    }
    {
        //var x = Linspace(-8, 8, 40); var y = Linspace(-8, 8, 40);
        //(Matrix X, Matrix Y) = Meshgrid(x, y);
        //var R = Sqrt(X.Pow(2) + Y.Pow(2)) + 1e-12;
        //var Z = Sin(R) / R;
        //Plot3D.Clear();
        //Plot3D.Title("3D Sombrero Sinc Surface");
        //Plot3D.SetColormap(0); // 0: Viridis, 1: Plasma, 2: Hot, 5: Jet
        //Plot3D.Surf(X, Y, Z, "Sombrero Mesh");
        //Plot3D.Show();
    }
    {
        static double ZfactorHY(double Pr, double Tr)
        {
            if (Pr == 0) return 1;
            double t = 1 / Tr, tm1, tm1e2, A, B, C, D, r, y2, y3, y4, Den;
            tm1 = 1 - t; tm1e2 = tm1 * tm1;
            A = 0.06125 * t * Exp(-1.2 * Pow(1 - t, 2));
            B = t * (14.76 - t * (9.76 - t * 4.58));
            C = t * (90.7 - t * (242.2 - t * 42.4));
            D = 2.18 + 2.82 * t; r = A * Pr;
            var yfunc = new Func<double, double>(y =>
            {
                y2 = y * y; y3 = y2 * y; y4 = y3 * y; Den = Pow(1 - y, 3);
                return -A * Pr + (y + y2 + y3 - y4) / Den - B * y2 + C * Pow(y, D);
            });
            r *= Pr < 5 ? 2 : 1; r /= Pr > 13 ? 2 : 1;
            return A * Pr / Fsolve(yfunc, r);
        }

        // set up ressure and temperature mesh
        ColVec Pr = Linspace(0, 15, 501);
        double[] Tr = [1.05, 1.10, 1.15, 1.20, 1.25, 1.30, 1.35, 1.40, 1.45, 1.50,
                       1.60, 1.70, 1.80, 1.90, 2.00, 2.20, 2.40, 2.60, 2.80, 3.00];

        // compute z factors and plot them
        Matrix ZHY = Meshfun(ZfactorHY, Pr, Tr); Figure(640, 880);
        var z1 = Plot(Pr[Pr <= 8], ZHY[Pr <= 8, ..], "k"); GridOn(); HoldOn();
        var z2 = Plot(Pr[Pr >= 7], ZHY[Pr >= 7, ..], "k"); GridOn(); HoldOff();
        SetAxis(z1, X_Axis.Top, Y_Axis.Left, 0, 8, 0, 1.1);
        SetAxis(z2, X_Axis.Bottom, Y_Axis.Right, 7, 15, 0.9, 2.0);
        SaveAs("Hall_Yarborough_Chart.png");
        CloseFig();
    }
    {
        //double Area(ColVec x, ColVec y)
        //{
        //    x = Vcart(x, x[0]); y = Vcart(y, y[0]);
        //    return Abs(x[1..].T * y[..^1] - x[..^1].T * y[1..]) / 2.0;
        //}
        //(ColVec xl, ColVec yl) FillPoints(double theta, double f, double a, double b, ColVec x, ColVec y)
        //{
        //    double frac(double h, double phi) => Acos(h) - h * Sqrt(1 - h * h) - phi * pi;
        //    double h = Fzero(h => f <= 0.5 ? frac(h, f) : frac(h, 1 - f), [0, 1]), d1, d2, t;
        //    double A = -Sin(theta), B = Cos(theta), scale = Hypot(a * A, b * B), C = Sign(0.5 - f) * h * scale;
        //    List<double> xl = [], yl = []; int n = x.Numel;
        //    for (int i = 0; i < n; i++)
        //    {
        //        int j = (i + 1) % n;
        //        d1 = (A * x[i] + B * y[i] + C);
        //        d2 = (A * x[j] + B * y[j] + C);
        //        if (d1 <= 0) { xl.Add(x[i]); yl.Add(y[i]); }
        //        if (d1 * d2 < 0)
        //        {
        //            t = d1 / (d1 - d2);
        //            xl.Add(x[i] + t * (x[j] - x[i]));
        //            yl.Add(y[i] + t * (y[j] - y[i]));
        //        }
        //    }
        //    return (xl, yl);
        //}
        //ColVec t, x, y, xl, yl; double f = 0.2, a = 3, b = 1.5;
        //t = Linspace(0, 2 * pi);
        //x = a * Cos(t); y = b * Sin(t);
        //var plt = Plot(x, y, "k", 3);
        //HoldOn();
        //double TankArea = Area(x, y);
        //double theta = 0.0 * pi / 180.0;
        //(xl, yl) = FillPoints(theta, f, a, b, x, y);
        //var fluid = Fill(xl, yl, "b", 0.5);
        //AxisEqual();
        //SaveAs("TankFill.png");
        //double calculatedFluidArea = Area(xl, yl);
        //double expectedFluidArea = f * TankArea;
    }
    {
        //string name = "plot"; int n = 0;
        //SparseMatrix A = SparseMatrix.Bucky();
        //Action<ColVec, ColVec> plotfun = (x, y) =>
        //{
        //    Scatter(x, y, "ofb");
        //    SaveAs(name + n + ".png", 800, 400);
        //    n++;
        //};
        //A.MakeLU2(plotfun);
    }
    {
        //(var X, var Y) = Meshgrid(Linspace(-2 * pi, 2 * pi, 51), Linspace(0, 4 * pi, 51));
        //var Z = Sin(X) + Cos(Y);
        //Contour(X, Y, Z, 10);
        //SaveAs("Contour.png", 600, 400);
        //Contourf(X, Y, Z, 10);
        //SaveAs("Contourf.png", 600, 400);
    }
    {
        //double D = 0.01;                  // Diffusion coefficient
        //double growthRate = 1.0;          // Growth rate
        //double C_ambient = 0.0;           // Ambient/Boundary concentration

        //double[] r = Linspace(0, 5, 101); // Spatial grid [0, 5]
        //double[] t = Linspace(0, 6, 7);   // Time output points [0, 6]
        //(ColVec T, Matrix U) = Pdepe(
        //    m: 1,                                                                     // Geometry: 0 = Cartesian, 1 = Cylindrical, 2 = Spherical
        //    pdefun: (r, t, u, dudr) => (1.0, D * dudr, growthRate * u * (1.0 - u)),   // PDE components: (c, f, s) -> du/dt = D/r*d/dr(r*du/dr) + g*u*(1-u)
        //    icfun: r => r < 0.4 ? 1.0 : 0.0,                                          // Initial condition: u(r,0) = 1 for r < 0.4, else 0
        //    bcfun: (rl, ul, rr, ur, t) => (0, 1, ur - C_ambient, 0),                  // BCs: Symmetry at origin (du/dr = 0), Dirichlet at boundary (u(5,t) = C_ambient)
        //    x: r,                                                                     // Spatial discretization array
        //    t: t,                                                                     // Solution output times
        //    Odeset(Stats: true, AbsTol: 1e-5, OdeSolver: "ode85a"));                  // Ode options
        //Plot(r, U, Linewidth: 2); GridOn();
        //Title("Cylindrical Fisher-KPP Radial Wave Front (m = 1)");
        //Xlabel("Position r"); Ylabel("Population Density u(r,t)");
        //Legend(T.Select(time => $"t = {time:0.00}"));
        //SaveAs("Cylindrical_FisherKPP.png");
        //CloseFig();
    }
    {
        //(var X, var Y) = Meshgrid(Linspace(-3, 3));
        //var T1 = 3 * (1 - X).Pow(2);
        //var T2 = Exp(-X.Pow(2) - (Y + 1).Pow(2));
        //var T3 = 10 * (X / 5 - X.Pow(3) - Y.Pow(3));
        //var T4 = Exp(-X.Pow(2) - Y.Pow(2));
        //var T5 = Exp(-(X + 1).Pow(2) - Y.Pow(2)) / 3;
        //var Z = T1.Times(T2) - T3.Times(T4) - T5;
        //Contour(X, Y, Z, 20);
        //SaveAs("Contour.png", 600, 400);
    }
    {
        //int N = 50;
        //ColVec x = Rand(N), y = Rand(N);
        //DelaunayTriangulation DT = new(x, y);
        //TriPlot(x, y, DT, "b", 2); HoldOn();
        //Voronoi(x, y, DT, "g", 2);
        //ColVec xh = x[DT.Hull], yh = y[DT.Hull];
        //xh = Vcart(xh, xh[0]); yh = Vcart(yh, yh[0]);
        //Plot(xh, yh, "r", 2);
        //Axis([0, 1, 0, 1]);
        //SaveAs("zDV_Diagram.png", 600, 600);
        //List<ColVec> M = [x, y];
        //WriteMatrix(M, "Dln.txt");
    }
    {
        //// Reservoir Simulation
        //currenctdirectory = @"C:\Users\lateef.a.kareem\Documents\GitHub\SepalSolverBook\Morgana Data\";
        //Matrix Base = ReadMatrix("Base.txt");
        //var id = Base[.., 2] == 3075;

        //ColVec x = Base[id, 0], y = Base[id, 1];
        //Plot(x, y, "k");
        //var rx = x.Range(); var ry = y.Range();
    }
    {
        //// Morgana Field Development Plan
        //currenctdirectory = @"C:\Users\lateef.a.kareem\Documents\GitHub\SepalSolverBook\Morgana Data\";
        //Matrix Top = ReadMatrix("Top.txt"), Base = ReadMatrix("Base.txt");
        //double Area(Matrix Data, double level)
        //{
        //    var id = Data[.., 2] == level;
        //    ColVec x = Data[id, 0], y = Data[id, 1];
        //    x = Vcart(x, x[0]); y = Vcart(y, y[0]);
        //    return 0.5*Abs((x[..^1].Times(y[1..]) - y[..^1].Times(x[1..])).Sum());
        //}

        //// processing top
        //double[] toplevels = [..Top[.., 2].Distinct()], 
        //    baselevels = [..Base[.., 2].Distinct()], 
        //    alllevels = [.. toplevels.Union(baselevels)];

        //double[] allareas = [.. alllevels.Select(level => (toplevels.Contains(level)?Area(Top, level):0) - (baselevels.Contains(level)?Area(Base, level):0))];

        //for (int i = 0; i < alllevels.Length; i++) Console.WriteLine($"Level = {alllevels[i]}, Area = {allareas[i]}");

        //// RockVolume
        //double GrossRockVolume = 0.5*(allareas[0] + 2*allareas[1..^1].Sum() + allareas[^1])*(alllevels[1]-alllevels[0]);

        //// PretroPhysics Data

        //(double Mean, double StdDev) ComputeStatistics(ColVec data, bool isSample = true)
        //{
        //    // 1. Compute Mean
        //    double mean = data.Average();

        //    // 2. Compute Sum of Squares of Differences
        //    double sumOfSquares = (data - mean).SumSq();

        //    // 3. Compute Standard Deviation
        //    double divisor = isSample ? data.Numel - 1 : data.Numel;

        //    if (divisor <= 0) return (mean, 0.0); // Guard against single-element sample sets
        //    return (mean, Sqrt(sumOfSquares / divisor));
        //}

        //Matrix CapPress = ReadMatrix("CapPressure.txt"), NTGPoro = ReadMatrix("PetroPhysics.txt");
        //var (NTG_P50, NTGstd) = ComputeStatistics(NTGPoro[.., 0]);
        //var (Poro_P50, Porostd) = ComputeStatistics(NTGPoro[.., 1]);

        //// From PVT (P = 300bars, T = 363K)
        //Matrix PVT = ReadMatrix("PVT.txt");
        //ColVec P_pvt = PVT[.., 0], Z_pvt = PVT[.., 1], mu_pvt = PVT[.., 2],
        //    cgr_pvt = PVT[.., 3], Shrinkage = PVT[.., 4], P_Z_pvt = P_pvt.Div(Z_pvt);
        //double Pi = 300; // Initial reservoir pressure (psi)
        //var z = 0.95; var Bgi = 0.00336*0.95*363/Pi;
        //var rhog = 0.65*1.293*288*300/(363*0.95);

        //ColVec cPress = CapPress[.., 0], sPress = CapPress[.., 1];
        //double[] Sw = [..alllevels.Select(level => Interp1(cPress, sPress, Min(cPress.Max(), 9.8*(alllevels.Last() - level)*(1000 - rhog)*1e-5)))];
        //for (int i = 0; i < alllevels.Length; i++) Console.WriteLine($"Level = {alllevels[i]}, Saturation = {Sw[i]}");
        //double Swavg = Sw.Zip(allareas, (sw, area) => sw * area).Sum() / allareas.Sum();

        //var NTG_P90 = NTG_P50 - 1.282*NTGstd;
        //var NTG_P10 = NTG_P50 + 1.282*NTGstd;
        //var Poro_P90 = Poro_P50 - 1.282*Porostd;
        //var Poro_P10 = Poro_P50 + 1.282*Porostd;

        //var GIIP_P50 = GrossRockVolume*NTG_P50*Poro_P50*(1-Swavg)/Bgi;
        //var GIIP_P10 = GrossRockVolume*NTG_P10*Poro_P10*(1-Swavg)/Bgi;
        //var GIIP_P90 = GrossRockVolume*NTG_P90*Poro_P90*(1-Swavg)/Bgi;


        //// Production Data fro Merlin  
        //Matrix ProductionData = ReadMatrix("Merlin Production History.txt");
        //ColVec Time = ProductionData[.., 0], CumGasProd = ProductionData[.., 1], Pressure = ProductionData[.., 2];
        //ColVec P_Z = Pressure.Select(p => p/Interp1(P_pvt, Z_pvt, p)).ToArray();
        //// Use Regression to estimate the slope of P/Z vs CumGasProd, which is related to the initial gas in place.
        //var parMerlin = Polyfit([.. CumGasProd], [.. P_Z], 1);
        //var GIIP_Merlin = -parMerlin[1]/parMerlin[0];
        //var RF_Merlin = CumGasProd.Last()/GIIP_Merlin;
        //Figure(1000, 500);
        //Scatter(CumGasProd, P_Z, "fob"); HoldOn();
        //Plot([0, GIIP_Merlin], [parMerlin[1], 0], "k", 3);
        //Scatter(GIIP_Merlin, 0, "fog", 20);
        //Title("MerlinProdData"); Xlabel("CumGasProd"); Ylabel("P/Z");
        //HoldOff(); SaveAs("MerlinProdData.png"); CloseFig();

        //// Well Test Data
        //Matrix TestData = ReadMatrix("Well Test.txt");
        //ColVec Qipr = TestData[.., 0], Pipr = TestData[.., 1], Qipr_estimate;
        //ColVec LnQ = Log(Qipr), DelP2 = Pi*Pi - Pipr.Pow(2), LnDelP2 = Log(DelP2);
        //// Use Regression to estimate C and n in PressureSquared IPR
        //var par = Polyfit([.. LnDelP2], [.. LnQ], 1);
        //var n = par[0]; var C = Exp(par[1]);
        //HoldOn();
        //Scatter(Qipr, Pipr, "fob");
        //Plot(Qipr_estimate = C*DelP2.Pow(n), Pipr, "r", 2);
        //Xlabel("Q(m^3/day)"); Ylabel("P(bar)");
        //Title($"C = {C}, and n = {n}");
        //SaveAs("WellTest.png");

        //// VFP data
        //Matrix VFP = ReadMatrix("VFP.txt");
        //ColVec Qvfp = VFP[.., 0], Pvfp20 = VFP[.., 1], Pvfp40 = VFP[.., 2], Pvfp60 = VFP[.., 3], Pvfp80 = VFP[.., 4], Pvfp100 = VFP[.., 5];
        //Plot(Qvfp, VFP[.., 1..]);
        //Legend(["", "IPR", "VFP_20", "VFP_40", "VFP_60", "VFP_80", "VFP_100"], LowerRight);
        

        //var (nodq1, nodp1) = Intersection(Qipr_estimate, Pipr, Qvfp, Pvfp100); Scatter(nodq1, nodp1, "fog");
        //var (nodq2, nodp2) = Intersection(Qipr_estimate, Pipr, Qvfp, Pvfp80); Scatter(nodq2, nodp2, "fog");
        //var (nodq3, nodp3) = Intersection(Qipr_estimate, Pipr, Qvfp, Pvfp60); Scatter(nodq3, nodp3, "fog");
        //var (nodq4, nodp4) = Intersection(Qipr_estimate, Pipr, Qvfp, Pvfp40); Scatter(nodq4, nodp4, "fog");
        //var (nodq5, nodp5) = Intersection(Qipr_estimate, Pipr, Qvfp, Pvfp20); Scatter(nodq5, nodp5, "fog");
        //SaveAs("Nodal.png"); CloseFig();


        //Plot(Qipr_estimate = 2*C*DelP2.Pow(n), Pipr, "r", 2);
        //Xlabel("Q(m^3/day)"); Ylabel("P(bar)");
        //Title($"C = {C}, and n = {n}");
        //HoldOn();

        //// VFP data
        //Plot(Qvfp, VFP[.., 1..]);
        //Legend(["", "IPR", "VFP_20", "VFP_40", "VFP_60", "VFP_80", "VFP_100"], LowerRight);


        //var (nodq1e, nodp1e) = Intersection(Qipr_estimate, Pipr, Qvfp, Pvfp100); Scatter(nodq1e, nodp1e, "fog");
        //var (nodq2e, nodp2e) = Intersection(Qipr_estimate, Pipr, Qvfp, Pvfp80); Scatter(nodq2e, nodp2e, "fog");
        //var (nodq3e, nodp3e) = Intersection(Qipr_estimate, Pipr, Qvfp, Pvfp60); Scatter(nodq3e, nodp3e, "fog");
        //var (nodq4e, nodp4e) = Intersection(Qipr_estimate, Pipr, Qvfp, Pvfp40); Scatter(nodq4e, nodp4e, "fog");
        //var (nodq5e, nodp5e) = Intersection(Qipr_estimate, Pipr, Qvfp, Pvfp20); Scatter(nodq5e, nodp5e, "fog");
        //SaveAs("Nodal2Wells.png"); CloseFig();

        //// Comparing with Merlin
        //double Pabn = 75, Zabn = Interp1(P_pvt, Z_pvt, Pabn), 
        //    Zi = Interp1(P_pvt, Z_pvt, Pi), pz_i = Pi / Zi;
        //double RF = 1 - Pabn / Zabn / pz_i;

        //double pwf_abandonment = Interp1(Qvfp, Pvfp20, 0.2e6);
        //double pr_abandonment = Sqrt(Pow(0.2e6/C, 1/n) + pwf_abandonment*pwf_abandonment);

        //// assuming tha tlike Merlin, Morgana will also undergoing volumentric depletion
        //double RF2 = 1 - pr_abandonment / Interp1(P_pvt, Z_pvt, pr_abandonment) / pz_i;
        //double EUR_P10 = GIIP_P10*RF, EUR_P50 = GIIP_P50*RF, EUR_P90 = GIIP_P90*RF;
        

        //(ColVec Q, ColVec Pu, ColVec Pd, ColVec Thp, ColVec Cum, ColVec CumCond) 
        //    ProductionProfile(double EUR, double GIIP, double Nyears, double factor, int Nwells)
        //{
        //    double Qplt = Min(1e6, factor * EUR/((Nyears)*365));
        //    double pr = Pi, cumprod = 0, pu, pd;
        //    double initcond = Interp1(P_pvt, cgr_pvt, pr)*GIIP/1e6;
        //    List<ColVec> PVFP = [Pvfp100, Pvfp60, Pvfp20];
        //    List<double> THP = [100, 60, 20];
        //    int pindx = 0; ColVec pwf;
        //    List<double> Q = [], Pu = [], Pd = [], Thp = [], Cum = [], CumCond = [];
        //    for (int i = 0; i <= Nyears; i++)
        //    {
        //        pwf = Linspace(pr, 0, 10);
        //        DelP2 = pr*pr - pwf.Pow(2);
        //        Qipr_estimate = Nwells * C*DelP2.Pow(n);
        //        pu = Interp1(Qipr_estimate, pwf, Qplt);
        //        pd = Interp1(Qvfp, PVFP[pindx], Qplt);
        //        if(pu < pd)
        //        {
        //            if (pindx < 2)
        //            {
        //                pindx++;
        //                pd = Interp1(Qvfp, PVFP[pindx], Qplt);
        //            }
        //            else
        //            {
        //                (Qplt, pu) = Intersection(Qipr_estimate, pwf, Qvfp, PVFP[pindx]);
        //                pd = pu;
        //            }
        //        }
        //        Q.Add(Qplt); Pu.Add(pu); Pd.Add(pd); Thp.Add(THP[pindx]); Cum.Add(cumprod); 
        //        CumCond.Add(initcond - (GIIP - cumprod)*Interp1(P_pvt, cgr_pvt, pr)/1e6);
        //        cumprod += Qplt*365;
        //        pr = Interp1(P_Z_pvt, P_pvt, pz_i*(GIIP - cumprod)/GIIP);
        //    }
        //    while(Qplt > 0.2e6)
        //    {
        //        cumprod += Qplt*365;
        //        pr = Interp1(P_Z_pvt, P_pvt, pz_i*(GIIP - cumprod)/GIIP); 
        //        pwf = Linspace(pr, 0, 10);
        //        DelP2 = pr*pr - pwf.Pow(2);
        //        Qipr_estimate = Nwells * C*DelP2.Pow(n);
        //        (Qplt, pu) = Intersection(Qipr_estimate, pwf, Qvfp, PVFP[pindx]);
        //        pd = pu;
        //        Q.Add(Qplt); Pu.Add(pu); Pd.Add(pd); Thp.Add(THP[pindx]); Cum.Add(cumprod);
        //        CumCond.Add(initcond - (GIIP - cumprod)*Interp1(P_pvt, cgr_pvt, pr)/1e6);
        //    }
        //    return (Q, Pu, Pd, Thp, Cum, CumCond);
        //}

        //(ColVec Q, ColVec Pu, ColVec Pd, ColVec Thp, ColVec Cum, ColVec CumCond) 
        //    EnforcePlateauDeclineCondition(double EUR, double GIIP, int Nyears, int Nwells, double maxD)
        //{
        //    double f = 1;
        //    var (Q, Pu, Pd, Thp, Cum, CumCond) = ProductionProfile(EUR, GIIP, Nyears, f, Nwells);
        //    ColVec Ratio = Q[1..].Div(Q[..^1]);
        //    while (Q[Nyears] < Q[0] || Ratio.Any(r => r < (1 - maxD)))
        //    {
        //        f -= 0.01;
        //        (Q, Pu, Pd, Thp, Cum, CumCond) = ProductionProfile(EUR, GIIP, Nyears, f, Nwells);
        //        Ratio = Q[1..].Div(Q[..^1]);
        //    }
        //    return (Q, Pu, Pd, Thp, Cum, CumCond);
        //}

        //// High P90
        //double  maxDeclineRate = 0.3; int Nwells = 2, NplatYears = 10; ColVec index;
        //var (Q10, Pu10, Pd10, Thp10, Cum10, Cond10) = EnforcePlateauDeclineCondition(EUR_P10, GIIP_P10, NplatYears, Nwells, maxDeclineRate);
        //var (Q50, Pu50, Pd50, Thp50, Cum50, Cond50) = EnforcePlateauDeclineCondition(EUR_P50, GIIP_P50, NplatYears, Nwells, maxDeclineRate);
        //var (Q90, Pu90, Pd90, Thp90, Cum90, Cond90) = EnforcePlateauDeclineCondition(EUR_P90, GIIP_P90, NplatYears, Nwells, maxDeclineRate);

        //for (int i = 0; i < Q10.Numel; i++)
        //    Console.WriteLine($"{i}, {Q10[i]/1e6:F4}, {Thp10[i]:F4}, {Cum10[i]/1e6:F4}, {Cond10[i]/1e6:F4}");
        //Console.WriteLine("#################################################################################");
        //for (int i = 0; i < Q50.Numel; i++)
        //    Console.WriteLine($"{i}, {Q50[i]/1e6:F4}, {Thp50[i]:F4}, {Cum50[i]/1e6:F4}, {Cond50[i]/1e6:F4}");
        //Console.WriteLine("#################################################################################");
        //for (int i = 0; i < Q90.Numel; i++)
        //    Console.WriteLine($"{i}, {Q90[i]/1e6:F4}, {Thp90[i]:F4}, {Cum90[i]/1e6:F4}, {Cond90[i]/1e6:F4}");
        //Console.WriteLine("#################################################################################");


        //Figure(1000, 500);
        //index = Linspace(0, Q10.Numel, Q10.Numel);
        //Plot(index, Q10, "b", 3); HoldOn();
        //index = Linspace(0, Q50.Numel, Q50.Numel);
        //Plot(index, Q50, "g", 3);
        //index = Linspace(0, Q90.Numel, Q90.Numel);
        //Plot(index, Q90, "r", 3);
        //Xlabel("Time(years)"); 
        //Ylabel("Production Rate(m^3/Day)");
        //Title("Production Profile");
        //Legend(["P10", "P50", "P90"]);
        //SaveAs("Profile.png"); CloseFig();

        //Figure(1000, 500);
        //index = Linspace(0, Q10.Numel, Q10.Numel);
        //Plot(index, Cum10, "b", 3); HoldOn();
        //index = Linspace(0, Q50.Numel, Q50.Numel);
        //Plot(index, Cum50, "g", 3);
        //index = Linspace(0, Q90.Numel, Q90.Numel);
        //Plot(index, Cum90, "r", 3);
        //Xlabel("Time(years)");
        //Ylabel("Cumulative Production (m^3)");
        //Title("Cumulative Production Profile");
        //Legend(["P10", "P50", "P90"]);
        //SaveAs("CumulativeProductionProfile.png"); CloseFig();

        //Figure(1000, 500);
        //index = Linspace(0, Q10.Numel, Q10.Numel);
        //Plot(index, Cond10, "b", 3); HoldOn();
        //index = Linspace(0, Q50.Numel, Q50.Numel);
        //Plot(index, Cond50, "g", 3);
        //index = Linspace(0, Q90.Numel, Q90.Numel);
        //Plot(index, Cond90, "r", 3);
        //Xlabel("Time(years)");
        //Ylabel("Cumulative Condensate Production (m^3)");
        //Title("Cumulative Condensate Production Profile");
        //Legend(["P10", "P50", "P90"]);
        //SaveAs("CumulativeCondensateProductionProfile.png"); CloseFig();

        //Figure(1000, 500);
        //index = Linspace(0, Q10.Numel, Q10.Numel);
        //Plot(index, Pu10-Pd10, "b", 3); HoldOn();
        //index = Linspace(0, Q50.Numel, Q50.Numel);
        //Plot(index, Pu50-Pd50, "g", 3);
        //index = Linspace(0, Q90.Numel, Q90.Numel);
        //Plot(index, Pu90-Pd90, "r", 3);
        //Xlabel("Time(years)");
        //Ylabel("Choke Pressure Drop (bar)");
        //Title("Choke Pressure Drop ");
        //Legend(["P10", "P50", "P90"]);
        //SaveAs("ChokePressureDrop.png"); CloseFig();

        //Figure(1000, 500);
        //index = Linspace(0, Q10.Numel, Q10.Numel);
        //Plot(index, Thp10, "b", 3); HoldOn();
        //index = Linspace(0, Q50.Numel, Q50.Numel);
        //Plot(index, Thp50, "g", 3);
        //index = Linspace(0, Q90.Numel, Q90.Numel);
        //Plot(index, Thp90, "r", 3);
        //Xlabel("Time(years)");
        //Ylabel("Tubing Head Pressure (bar)");
        //Title("Tubing Head Pressure");
        //Legend(["P10", "P50", "P90"]);
        //SaveAs("TubingHeadPressure.png"); CloseFig();
    }
    //FormatLong();
    {
        //Matrix A = new double[,]
        //{
        //{ 0.1419,    0.6557,         0,         0,         0 },
        //{ 0.4218,    0.0357,    0.7431,         0,         0 },
        //{ 0,         0.8491,    0.3922,    0.2769,         0 },
        //{ 0,              0,    0.6555,    0.0462,    0.9502 },
        //{ 0,              0,         0,    0.0971,    0.0344 }
        //};

        ////A = A.T;
        //Console.WriteLine($"Matrix A = {A}");
        //var (U, S, V) = Svd(A, 5);
        ////Console.WriteLine($"Matrix U = {U}");
        ////Console.WriteLine($"Matrix S = {S}");
        ////Console.WriteLine($"Matrix V = {V}");

        //var A_recon = U*S*V.T;
        //Console.WriteLine($"Reconstructed A = {A_recon}");
        ////Console.WriteLine($"Reconstructed A = {A_recon.Full()}");
    }
    {
        //SparseMatrix A = new double[,]
        //{
        //{ 0.1419,    0.6557,         0,         0,         0 },
        //{ 0.4218,    0.0357,    0.7431,         0,         0 },
        //{ 0,         0.8491,    0.3922,    0.2769,         0 },
        //{ 0,              0,    0.6555,    0.0462,    0.9502 },
        //{ 0,              0,         0,    0.0971,    0.0344 }
        //};

        ////A = A.T;
        //Console.WriteLine($"Matrix A = {A.Full()}");
        //var (U, S, V) = Svd(A, 5);
        ////Console.WriteLine($"Matrix U = {U.Full()}");
        ////Console.WriteLine($"Matrix S = {S.Full()}");
        ////Console.WriteLine($"Matrix V = {V.Full()}");

        //var A_recon = U*S*V.T;
        //Console.WriteLine($"Reconstructed A = {A_recon.Full()}");
        ////Console.WriteLine($"Reconstructed A = {A_recon.Full()}");
    }
    {
        //Matrix A = new double[,]
        //{
        //{ 0.8147,    0.9134,    0.2785,    0.9649,    0.9572 },
        //{ 0.9058,    0.6324,    0.5469,    0.1576,    0.4854 },
        //{ 0.1270,    0.0975,    0.9575,    0.9706,    0.8003 }
        //};

        //Console.WriteLine($"Matrix A = {A}");
        //var (U, S, V) = Svd(A);
        //Console.WriteLine($"Matrix U = {U}");
        //Console.WriteLine($"Matrix S = {S}");
        //Console.WriteLine($"Matrix V = {V}");

        //Console.WriteLine($"Matrix UTU = {U.T*U}");
        //Console.WriteLine($"Matrix UUT = {U*U.T}");
        //Console.WriteLine($"Matrix VTV = {V.T*V}");
        //Console.WriteLine($"Matrix VVT = {V*V.T}");
    }
}

{
    //// Super heated water table
    //// Absolute Pressure (kPa)
    //double[] P = { 10, 50, 75, 100, 150, 400 };

    //// Temperature (°C)
    //double[] T = { 100, 150, 200, 250, 300, 360, 420, 500 };

    //// Specific Volume v (m³/kg)
    //double[,] v =
    //    {
    //        { 17.196, 19.512, 21.825, 24.136, 26.445, 29.216, 31.986, 35.679 },
    //        { 3.418, 3.889, 4.356, 4.820, 5.284, 5.839, 6.394, 7.134 },
    //        { 2.270, 2.587, 2.900, 3.211, 3.520, 3.891, 4.262, 4.755 },
    //        { 1.6958, 1.9364, 2.172, 2.406, 2.639, 2.917, 3.195, 3.565 },
    //        { double.NaN, 1.2853, 1.4443, 1.6012, 1.7570, 1.9432, 2.129, 2.376 },
    //        { double.NaN, 0.4708, 0.5342, 0.5951, 0.6548, 0.7257, 0.7960, 0.8893 }
    //    };

    //// Enthalpy h (kJ/kg)
    //double[,] h =
    //    {
    //        { 2687.5, 2783.0, 2879.5, 2977.3, 3076.5, 3197.6, 3320.9, 3489.1 },
    //        { 2682.5, 2780.1, 2877.7, 2976.0, 3075.5, 3196.8, 3320.4, 3488.7 },
    //        { 2679.4, 2778.2, 2876.5, 2975.2, 3074.9, 3196.4, 3320.0, 3488.4 },
    //        { 2672.2, 2776.4, 2875.3, 2974.3, 3074.3, 3195.9, 3319.6, 3488.1 },
    //        { double.NaN, 2772.6, 2872.9, 2972.7, 3073.1, 3195.0, 3318.9, 3487.6 },
    //        { double.NaN, 2752.8, 2860.5, 2964.2, 3066.8, 3190.3, 3315.3, 3484.9 }
    //    };

    //// Entropy s (kJ/kg·K)
    //double[,] s =
    //    {
    //        { 8.4479, 8.6882, 8.9038, 9.1002, 9.2813, 9.4821, 9.6682, 9.8978 },
    //        { 7.6947, 7.9401, 8.1580, 8.3556, 8.5373, 8.7385, 8.9249, 9.1546 },
    //        { 7.5009, 7.7496, 7.9690, 8.1673, 8.3493, 8.5508, 8.7374, 8.9672 },
    //        { 7.3614, 7.6134, 7.8343, 8.0333, 8.2158, 8.4175, 8.6042, 8.8342 },
    //        { double.NaN, 7.4193, 7.6433, 7.8438, 8.0720, 8.2293, 8.4163, 8.6466 },
    //        { double.NaN, 6.9299, 7.1706, 7.3789, 7.5662, 7.7712, 7.9598, 8.1913 }
    //    };
    //Console.WriteLine("==============================================================");
    //Console.WriteLine($"Enthalpy at P = {39}, T = {102} is {Interp2(P, T, h, 39, 102)}");
    //Console.WriteLine($"specific volume at P = {39}, T = {102} is {Interp2(P, T, v, 39, 102)}");
    //Console.WriteLine($"entropy at P = {39}, T = {102} is {Interp2(P, T, s, 39, 102)}");
}

{
    //// T: Temperature (°C)
    //double[] T = { 85, 90, 95, 100, 110, 120, 130, 140, 150, 160, 170, 180, 190,
    //    200, 210, 220, 230, 240, 250, 260, 270, 280, 290, 300, 320, 340, 360 };

    //// P: Pressure (bar)
    //double[] P = { 0.5783, 0.7013, 0.8455, 1.013, 1.433, 1.985, 2.701, 3.613, 4.758,
    //    6.178, 7.916, 10.02, 12.54, 15.54, 19.06, 23.18, 27.95, 33.44, 39.73, 46.88,
    //    54.98, 64.11, 74.36, 85.81, 112.7, 145.9, 186.5 };

    //// vf: Spec. Vol. Sat. Liquid (m³/kg) - Adjusted for X1000 scale
    //double[] v_f = { 0.001033, 0.001036, 0.001039, 0.001044, 0.001052, 0.001060,
    //    0.001069, 0.001080, 0.001091, 0.001102, 0.001114, 0.001127, 0.001141,
    //    0.001156, 0.001172, 0.001190, 0.001209, 0.001229, 0.001251, 0.001275,
    //    0.001302, 0.001332, 0.001365, 0.001403, 0.001499, 0.001638, 0.001893 };

    //// vg: Spec. Vol. Sat. Vapor (m³/kg)
    //double[] v_g = { 2.828, 2.361, 1.982, 1.673, 1.21, 0.892, 0.669, 0.509, 0.393,
    //    0.307, 0.243, 0.194, 0.157, 0.127, 0.104, 0.086, 0.072, 0.06, 0.05, 0.042,
    //    0.036, 0.03, 0.026, 0.022, 0.015, 0.011, 0.007 };

    //// uf: Int. Energy Sat. Liquid (kJ/kg)
    //double[] u_f = { 355.8, 376.8, 397.9, 418.9, 461.1, 503.5, 546.0, 588.7, 631.7,
    //    674.9, 718.3, 762.1, 806.2, 850.6, 895.5, 940.8, 986.7, 1033, 1080, 1128,
    //    1177, 1227, 1279, 1332, 1445, 1570, 1725 };

    //// ug: Int. Energy Sat. Vapor (kJ/kg)
    //double[] u_g = { 2488, 2494, 2501, 2507, 2518, 2529, 2540, 2550, 2559, 2568,
    //    2576, 2584, 2589, 2596, 2600, 2603, 2603, 2603, 2603, 2600, 2592, 2587,
    //    2573, 2560, 2531, 2462, 2351 };

    //// hf: Enthalpy Sat. Liquid (kJ/kg)
    //double[] enthah_flpyLiq = { 355.9, 376.9, 398.0, 419.0, 461.3, 503.7, 546.3, 589.1,
    //    632.2, 675.5, 719.2, 763.2, 807.6, 852.4, 897.8, 943.6, 990.1, 1037.3, 1085.3,
    //    1134.4, 1184.5, 1236.0, 1289.0, 1344.0, 1461.5, 1594.1, 1760.5 };

    //// hg: Enthalpy Sat. Vapor (kJ/kg)
    //double[] h_g = { 2652, 2660, 2668, 2676, 2691, 2706, 2720, 2734, 2746, 2758, 2769,
    //    2778, 2786, 2793, 2798, 2802, 2804, 2804, 2802, 2797, 2790, 2780, 2766, 2749,
    //    2700, 2622, 2481 };

    //// sf: Entropy Sat. Liquid (kJ/kg*K)
    //double[] s_f = { 1.134, 1.193, 1.250, 1.307, 1.418, 1.528, 1.634, 1.739, 1.842, 1.943,
    //    2.042, 2.140, 2.236, 2.331, 2.425, 2.518, 2.610, 2.702, 2.793, 2.884, 2.975, 3.067,
    //    3.159, 3.253, 3.448, 3.659, 3.915 };

    //// sg: Entropy Sat. Vapor (kJ/kg*K)
    //double[] s_g = { 7.544, 7.479, 7.416, 7.355, 7.239, 7.130, 7.027, 6.930, 6.838, 6.750,
    //    6.666, 6.586, 6.508, 6.432, 6.358, 6.286, 6.215, 6.144, 6.073, 6.002, 5.930, 5.857,
    //    5.782, 5.704, 5.536, 5.336, 5.053 };

    //// Lets compute all themophysical parameters at temp T = 257C
    //Console.WriteLine($"Pressure at T = 257 = {Interp1(T, P, 257)}");
    //Console.WriteLine($"Gas Entrophy at T = 257 = {Interp1(T, s_g, 257)}");
    //Console.WriteLine($"Liquid Enthropy at T = 257 = {Interp1(T, s_f, 257)}");
    //Console.WriteLine($"Gas Specific Volume at T = 257 = {Interp1(T, v_g, 257)}");
}