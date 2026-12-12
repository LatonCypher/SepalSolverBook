using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.TrainingFiles.Chapter_00_Getting_Started_with_SepalSolver_Studio
{
    public class Section_20_Exercise
    {
        public static void Run()
        {
            /// <BookContent>
            ///
            /// <header 1> Exercises: Getting Started with SepalSolver Studio </header>
            ///
            /// These exercises test your mastery of the SepalSolver Studio workspace,
            /// interactive Command Window (REPL), script execution workflows, variable
            /// inspection, and plotting tools covered in Chapter 1.
            ///
            /// <header 2> Exercise 1: Workspace Orientation and Panel Roles </header>
            ///
            /// Launch SepalSolver Studio and locate the five core workspace panels:
            /// the **Files Explorer (Current Folder)**, the **Multi-Tab Code Editor**,
            /// the **Plot & Multiplot Visualizer**, the **Interactive Command Window (REPL)**,
            /// and the **Workspace Variable Inspector**. In your own notes, describe how
            /// executing a statement in the Command Window updates the Workspace Variable
            /// Inspector differently from editing a file in the Multi-Tab Code Editor without
            /// running it.
            ///
            /// <header 2> Exercise 2: Working Directory Setup </header>
            ///
            /// Using the **Files Explorer (Current Folder)** panel, navigate to a clean
            /// working directory for your Chapter 1 exercises. Verify in the Command Window
            /// that your current working path matches the folder shown in the Files Explorer,
            /// and create a subfolder named ``Chapter1_Labs`` to store your scripts.
            ///
            /// <header 2> Exercise 3: Interactive Scalar Arithmetic in the REPL (Guided) </header>
            ///
            /// Use the **Interactive Command Window (REPL)** to evaluate basic scientific
            /// expressions and observe how results are assigned and displayed in the workspace.
            ///
            /// <math>
            ///     z = \frac{\sin(\pi / 4) + \sqrt{16}}{2.5^2}
            /// </math>
            ///
            /// <code>
            {
                // Step 1: In the Command Window, compute the numerator sin(pi / 4) + sqrt(16)
                //         and assign it to a variable named 'num'.

                // Step 2: Compute the denominator 2.5^2 and assign it to 'den'.

                // Step 3: Divide 'num' by 'den', store the result in 'z', and print its value
                //         to the Command Window.

                // Step 4: Observe how 'num', 'den', and 'z' appear in the Workspace Variable Inspector.
            }
            /// </code>
            ///
            /// <header 2> Exercise 4: Suppressing Output vs. Immediate Display </header>
            ///
            /// In the Command Window, define a row vector :math:`x` containing 100 evenly
            /// spaced points between :math:`0` and :math:`2\pi`. Compare the console behavior
            /// when terminating the statement with a semicolon versus omitting it, and
            /// explain why output suppression is critical when working with large arrays.
            ///
            /// <header 2> Exercise 5: Auditing the Workspace with Built-in Environment Commands (Guided) </header>
            ///
            /// Populate the workspace with variables of different types and dimensions, then
            /// use built-in environment commands to inspect memory footprint and clean up
            /// unused variables.
            ///
            /// <code>
            {
                // Step 1: Create a scalar double 'alpha', a 1x5 row vector 'v', and a 4x4 matrix 'M'
                //         in the Command Window.

                // Step 2: Run the 'whos' command to inspect the name, size, bytes, and class/type
                //         of every active variable in the workspace.

                // Step 3: Clear only the vector 'v' from memory, then re-run 'whos' to confirm
                //         that 'alpha' and 'M' remain intact.

                // Step 4: Clear the entire workspace and verify that the Workspace Variable Inspector
                //         is empty.
            }
            /// </code>
            ///
            /// <header 2> Exercise 6: Command History Recall and Editing </header>
            ///
            /// Evaluate three distinct algebraic expressions sequentially in the Command Window.
            /// Use the Command Window history navigation keys to recall the second expression,
            /// modify one of its numerical constants, and re-execute it without retyping the
            /// entire line.
            ///
            /// <header 2> Exercise 7: Operator Precedence and Built-in Constants </header>
            ///
            /// Evaluate the following expressions in the Command Window and verify that your
            /// parentheses enforce the exact intended order of operations:
            ///
            /// <math>
            ///     a = e^{-0.5} \cos\left(\frac{\pi}{3}\right), \qquad b = \frac{1 + 2 \times 3^2}{4 - 1.5}
            /// </math>
            ///
            /// Confirm both values in the Workspace Variable Inspector.
            ///
            /// <header 2> Exercise 8: Creating and Saving Your First Script (Guided) </header>
            ///
            /// Transition from interactive REPL commands to a reusable script file in the
            /// **Multi-Tab Code Editor**.
            ///
            /// <code>
            {
                // Step 1: Open a new script tab in the Multi-Tab Code Editor and save it as
                //         'free_fall.cs' inside your current working folder.

                // Step 2: Define gravitational acceleration g = 9.81 and a time grid t from 0 to 5 s
                //         with 50 points.

                // Step 3: Compute vertical velocity v = g * t and displacement s = 0.5 * g * t^2.

                // Step 4: Execute the entire script using the Run control or keyboard shortcut,
                //         and verify that 't', 'v', and 's' populate the Workspace Variable Inspector.
            }
            /// </code>
            ///
            /// <header 2> Exercise 9: Multi-Tab Script Management </header>
            ///
            /// Open two separate script tabs in the Multi-Tab Code Editor: one defining input
            /// parameters (``params.cs``) and a second computing derived quantities from those
            /// parameters (``compute.cs``). Run ``params.cs`` first, then run ``compute.cs``,
            /// and explain how both scripts share state through the active workspace.
            ///
            /// <header 2> Exercise 10: Selective Execution and Debugging Workflow (Guided) </header>
            ///
            /// Practice isolating and testing individual sections of a longer script without
            /// re-running expensive setup code.
            ///
            /// <code>
            {
                // Step 1: Write a script containing three logical blocks: (a) grid initialization,
                //         (b) polynomial evaluation, and (c) summary statistics (min, max, mean).

                // Step 2: Run the full script once so all variables exist in the workspace.

                // Step 3: Modify only the formula inside block (b), highlight those lines in the
                //         Multi-Tab Code Editor, and execute only the selection using the selection-run
                //         shortcut.

                // Step 4: Verify in the Workspace Variable Inspector that block (b) updated while
                //         block (a) variables were not recomputed.
            }
            /// </code>
            ///
            /// <header 2> Exercise 11: Diagnosing Syntax and Runtime Errors </header>
            ///
            /// Intentionally introduce a mismatched matrix dimension error and an undefined
            /// variable reference inside a script. Execute the script, read the diagnostic
            /// message reported in the Command Window, fix both defects, and re-run cleanly.
            ///
            /// <header 2> Exercise 12: Basic Line Plot Styling (Guided) </header>
            ///
            /// Generate a clean, publication-ready 2D line plot in the **Plot & Multiplot Visualizer**.
            ///
            /// <math>
            ///     y(x) = e^{-0.2x} \sin(2x), \qquad x \in [0, 10]
            /// </math>
            ///
            /// <code>
            {
                // Step 1: Create a linearly spaced vector 'x' with 300 points on [0, 10].

                // Step 2: Evaluate y = exp(-0.2 * x) .* sin(2 * x) element-wise.

                // Step 3: Plot 'y' versus 'x' in the Plot Visualizer.

                // Step 4: Add a descriptive title, x-axis label ("Time (s)"), y-axis label
                //         ("Amplitude"), and enable grid lines for readability.
            }
            /// </code>
            ///
            /// <header 2> Exercise 13: Multi-Curve Comparison with Legends </header>
            ///
            /// On a single figure in the Plot Visualizer, plot three decaying oscillations
            /// :math:`y_k(t) = e^{-\zeta_k t}\cos(3t)` for damping ratios
            /// :math:`\zeta_1 = 0.1`, :math:`\zeta_2 = 0.3`, and :math:`\zeta_3 = 0.7` over
            /// :math:`t \in [0, 8]`. Distinguish the curves by color or line style and attach
            /// a clear legend identifying each damping ratio.
            ///
            /// <header 2> Exercise 14: Multiplot Layout for Related Signals (Guided) </header>
            ///
            /// Use the **Plot & Multiplot Visualizer** to display position, velocity, and
            /// acceleration of a harmonic oscillator in stacked subplots rather than overlapping
            /// them on one axis.
            ///
            /// <code>
            {
                // Step 1: Define time vector 't' from 0 to 4*pi with 400 points and angular
                //         frequency omega = 1.5.

                // Step 2: Compute displacement x(t) = cos(omega * t), velocity v(t) = -omega * sin(omega * t),
                //         and acceleration a(t) = -omega^2 * cos(omega * t).

                // Step 3: Configure a 3x1 multiplot grid in the Plot & Multiplot Visualizer.

                // Step 4: Plot x(t) in panel 1, v(t) in panel 2, and a(t) in panel 3, giving
                //         each subplot its own y-axis label and title.
            }
            /// </code>
            ///
            /// <header 2> Exercise 15: Zooming, Panning, and Exporting Figures </header>
            ///
            /// Plot the high-frequency beat signal :math:`s(t) = \cos(20t) + \cos(22t)` over
            /// :math:`t \in [0, 10]`. Use the interactive toolbar in the Plot Visualizer to
            /// zoom into a single beat envelope between :math:`t = 1` and :math:`t = 3`,
            /// inspect peak coordinates, and export the zoomed view as an image file.
            ///
            /// <header 2> Exercise 16: Inspecting Matrix Dimensions and Elements (Guided) </header>
            ///
            /// Construct a structured matrix in the workspace and verify its shape, individual
            /// entries, and summary properties using both the **Workspace Variable Inspector**
            /// and Command Window queries.
            ///
            /// <code>
            {
                // Step 1: Create a 5x4 matrix 'A' filled with distinct numerical entries.

                // Step 2: Double-click or open 'A' in the Workspace Variable Inspector to view
                //         its tabular grid layout.

                // Step 3: In the Command Window, query the row count, column count, and total
                //         number of elements of 'A'.

                // Step 4: Extract the element at row 3, column 2 and modify it in the Command Window,
                //         confirming that the Workspace Variable Inspector reflects the new value immediately.
            }
            /// </code>
            ///
            /// <header 2> Exercise 17: Tracking Variable Updates Across Iterative Calculations </header>
            ///
            /// Write a short script that updates a state vector :math:`x_{k+1} = 0.85 x_k + 1.5`
            /// starting from :math:`x_0 = 0` for :math:`k = 1, \dots, 15`. Store the history of
            /// all 15 iterates in a vector, inspect the final value in the Workspace Variable
            /// Inspector, and verify that it approaches the analytical steady state :math:`x^* = 10`.
            ///
            /// <header 2> Exercise 18: Memory Footprint Comparison of Dense Arrays </header>
            ///
            /// Create three square matrices of sizes :math:`50 \times 50`, :math:`200 \times 200`,
            /// and :math:`500 \times 500`. Use ``whos`` to record the exact byte allocation of each
            /// matrix and verify that memory scales quadratically with matrix dimension :math:`N`.
            ///
            /// <header 2> Exercise 19: Complete Hands-On Workflow — RC Circuit Charging (Guided) </header>
            ///
            /// Combine script authoring, workspace inspection, and multi-curve visualization
            /// in an end-to-end simulation of a resistor-capacitor (RC) charging circuit:
            ///
            /// <math>
            ///     V_C(t) = V_0 \left(1 - e^{-t / (RC)}\right), \qquad I(t) = \frac{V_0}{R} e^{-t / (RC)}
            /// </math>
            ///
            /// <code>
            {
                // Step 1: Create a new script named 'rc_circuit_lab.cs' and clear existing workspace
                //         variables at the top of the script.

                // Step 2: Set supply voltage V0 = 12.0 V, resistance R = 1000.0 Ohm, and capacitance
                //         C = 0.002 F (time constant tau = R * C = 2.0 s).

                // Step 3: Build a time grid 't' spanning 0 to 5*tau with 250 points, then compute
                //         capacitor voltage V_C(t) and circuit current I(t).

                // Step 4: Run the script and verify via 'whos' that V_C and I have matching dimensions.

                // Step 5: Plot V_C(t) and I(t) in a 2x1 multiplot figure with descriptive titles,
                //         axis labels, and legends.
            }
            /// </code>
            ///
            /// <header 2> Exercise 20: Complete Hands-On Workflow — Projectile Trajectory Sweep </header>
            ///
            /// Build a complete, self-contained SepalSolver Studio script named ``projectile_lab.cs``
            /// that models ideal projectile motion :math:`x(t) = v_0 \cos(\theta) t` and
            /// :math:`y(t) = v_0 \sin(\theta) t - \frac{1}{2} g t^2` with :math:`v_0 = 30\text{ m/s}`
            /// and :math:`g = 9.81\text{ m/s}^2` across four launch angles
            /// :math:`\theta \in \{20^\circ, 35^\circ, 45^\circ, 60^\circ\}`.
            ///
            /// Your workflow must:
            /// 1. Compute trajectories over the flight duration of each launch angle.
            /// 2. Plot all four trajectories :math:`y` versus :math:`x` on a single figure with
            ///    a legend, grid lines, and axis labels.
            /// 3. Store the maximum horizontal range of each angle in a summary vector ``ranges``
            ///    and verify in the Workspace Variable Inspector that :math:`45^\circ` achieves the
            ///    maximum range.
            ///
            /// </BookContent>
        }
    }
}
