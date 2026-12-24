using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.TrainingFiles.Chapter_12_Neural_Networks
{
    internal class Section_01_NeuralNetwork
    {
        public static void Run()
        {
            /// <BookContent>
            ///
            /// <header 2> 1. Creating and Training Neural Networks </header>
            ///
            /// A **feedforward neural network** (also called a Multilayer Perceptron, or MLP) represents a parameterized nonlinear mapping :math:`\hat{y} = \mathcal{N}(x; \theta)` built by composing affine transformations with element-wise nonlinear activation functions.
            ///
            /// Mathematical Foundation
            ///
            /// **1. Forward Propagation**
            /// Given an input vector :math:`h^{(0)} = x \in \mathbb{R}^{n_0}`, a network with :math:`L` layers computes hidden representations recursively for :math:`\ell = 1, \dots, L - 1` and produces a linear output layer at :math:`\ell = L`:
            /// <math>
            ///     h^{(\ell)} = \sigma\!\left(W^{(\ell)} h^{(\ell - 1)} + b^{(\ell)}\right), \qquad
            ///     \hat{y} = W^{(L)} h^{(L - 1)} + b^{(L)}
            /// </math>
            /// where :math:`W^{(\ell)} \in \mathbb{R}^{n_\ell \times n_{\ell - 1}}` and :math:`b^{(\ell)} \in \mathbb{R}^{n_\ell}` are the trainable weights and biases collected into :math:`\theta = \{W^{(\ell)}, b^{(\ell)}\}_{\ell=1}^{L}`, and :math:`\sigma(\cdot)` is the activation function.
            /// By the **Universal Approximation Theorem**, even a single sufficiently wide hidden layer with a non-polynomial activation can approximate any continuous function on a compact domain to arbitrary accuracy; deeper architectures often represent oscillatory or multi-scale functions with far fewer parameters.
            ///
            /// **2. Loss Minimization and Backpropagation**
            /// Training adjusts :math:`\theta` to minimize an empirical loss :math:`\mathcal{L}(\theta)` over :math:`N` input-output pairs :math:`\{(x_i, y_i)\}_{i=1}^{N}`. By default, ``NeuralNet.Fit`` minimizes the **Mean Squared Error (MSE)**:
            /// <math>
            ///     \mathcal{L}_{\text{MSE}}(\theta) = \frac{1}{N} \sum_{i=1}^{N} \left\|\mathcal{N}(x_i; \theta) - y_i\right\|_2^2
            /// </math>
            /// Gradients :math:`\nabla_\theta \mathcal{L}` are computed exactly via reverse-mode automatic differentiation (**backpropagation**) and applied iteratively using the **Adam** adaptive moment optimizer. Users can also supply any differentiable ``customLoss`` delegate (such as robust Huber or weighted physics penalties).
            ///
            /// <header 3> SepalSolver NeuralNet API </header>
            ///
            /// SepalSolver exposes neural network construction, training, and inference through the ``NeuralNet`` class and ``TrainSet`` configuration object:
            ///
            /// <signature>
            /// // Construct a feedforward network: layerSizes = [n_in, h1, h2, ..., n_out]
            /// var net = new NeuralNet(
            ///     string name,
            ///     int[] layerSizes,
            ///     ActivationType activation = ActivationType.ReLU,
            ///     WeightInit init = WeightInit.XavierNormal);
            ///
            /// // Train on input/target tensors with optional custom loss and TrainSet
            /// net.Fit(torch.Tensor x, torch.Tensor y,
            ///         Func<torch.Tensor, torch.Tensor, torch.Tensor>? customLoss = null,
            ///         TrainSet? options = null);
            ///
            /// // Evaluate on a single float[] input sample or batched Tensor
            /// float[] yHat = net.Predict(float[] input);
            /// torch.Tensor yBatch = net.forward(torch.Tensor x);
            /// </signature>
            ///
            /// <table> Activation Functions and Weight Initialization Options
            /// Category | Enum Values | Recommended Use Case
            /// ``ActivationType`` | ``ReLU``, ``LeakyReLU``, ``ELU`` | Piecewise-linear regression, classification, fast convergence with ``KaimingNormal``
            /// ``ActivationType`` | ``Tanh``, ``Sigmoid`` | Smooth bounded function approximation and differential-equation PINNs with ``XavierNormal``
            /// ``ActivationType`` | ``GELU``, ``SiLU`` | Smooth modern activations excelling at multi-frequency and 2D surrogate modeling
            /// ``WeightInit`` | ``XavierNormal``, ``XavierUniform`` | Variance-preserving initialization for symmetric smooth activations (``Tanh``, ``GELU``, ``SiLU``)
            /// ``WeightInit`` | ``KaimingNormal``, ``Default`` | He initialization tailored for ``ReLU`` / ``LeakyReLU`` hidden layers
            /// </table>
            ///
            /// <table> Key TrainSet Configuration Properties
            /// Property | Type | Description
            /// ``Epochs`` | ``int`` | Total number of optimization epochs (Adam) or outer iterations (L-BFGS)
            /// ``LearningRate`` | ``double`` | Step size for Adam (typically :math:`10^{-3}` to :math:`10^{-2}`) or L-BFGS (typically :math:`1.0`)
            /// ``Verbose`` | ``bool`` | Enables periodic training loss reporting to the console
            /// ``Printstride`` | ``int`` | Interval (in epochs/iterations) between console progress lines
            /// ``HistorySize`` | ``int`` | Number of curvature pairs stored by ``FitPINN_LBFGS``
            /// ``ToleranceGrad`` / ``ToleranceChange`` | ``double`` | Stopping tolerances for L-BFGS convergence
            /// </table>
            ///
            /// <note>
            /// Always match the weight initialization to the chosen activation function: pair ``XavierNormal`` or ``XavierUniform`` with smooth activations (``Tanh``, ``GELU``, ``SiLU``), and pair ``KaimingNormal`` with ``ReLU`` or ``LeakyReLU``. Call ``torch.random.manual_seed(seed)`` before constructing a network whenever reproducible training results are required.
            /// </note>
            ///
            /// ---
            ///
            /// <header 3> Applied Examples </header>
            ///
            /// <example 1> Creating and Training a Feedforward Network for 1D Nonlinear Regression
            /// Train a ``[1, 32, 32, 1]`` network with ``Tanh`` activations to learn the multi-frequency signal :math:`y(x) = \sin(2\pi x) + 0.3\cos(6\pi x)` from 100 noisy observations on :math:`x \in [0, 1]`:
            ///
            /// <code>
            {
                torch.random.manual_seed(42);
                int nTrain = 100;
                ColVec xGrid = Linspace(0.0, 1.0, nTrain);
                ColVec yExact = Sin(2.0 * pi * xGrid) + 0.3 * Cos(6.0 * pi * xGrid);
                ColVec yNoisy = yExact + 0.05 * (ColVec)Randn(nTrain);

                // Convert training samples to [N, 1] float32 tensors
                float[] xData = xGrid.Select(v => (float)v).ToArray();
                float[] yData = yNoisy.Select(v => (float)v).ToArray();
                var xTrain = torch.tensor(xData, [nTrain, 1]);
                var yTrain = torch.tensor(yData, [nTrain, 1]);

                // Build and train the neural network
                var net = new NeuralNet("WaveNet", [1, 32, 32, 1], ActivationType.Tanh, WeightInit.XavierNormal);
                var opts = new TrainSet { Epochs = 1200, LearningRate = 0.01, Verbose = true, Printstride = 400 };

                tic();
                net.Fit(xTrain, yTrain, options: opts);
                double elapsed = toc();

                // Evaluate trained network on a dense test grid
                ColVec xTest = Linspace(0.0, 1.0, 200);
                ColVec yTrueTest = Sin(2.0 * pi * xTest) + 0.3 * Cos(6.0 * pi * xTest);
                ColVec yPred = xTest.Select(x => (double)net.Predict([(float)x])[0]).ToArray();
                double rmse = Sqrt((yPred - yTrueTest).SumSq() / xTest.Numel);
                Console.WriteLine($"Validation RMSE: {rmse:E3} (trained in {elapsed:F2} s)");

                Scatter(xGrid, yNoisy, "ok", 5); HoldOn();
                Plot(xTest, yTrueTest, "b--", Linewidth: 2);
                Plot(xTest, yPred, "r-", Linewidth: 2); GridOn(); HoldOff();
                Xlabel("x"); Ylabel("y");
                Title("1D Nonlinear Regression with SepalSolver NeuralNet");
                Legend(["Noisy Training Data", "True Signal", "NeuralNet Prediction"], UpperRight);
                SaveAs("NN_1D_Nonlinear_Regression.png");
                CloseFig();
            }
            /// </code>
            /// </example>
            ///
            /// <example 2> Comparing Activation Functions on a Smooth Oscillatory Signal
            /// Compare ``ReLU`` (with ``KaimingNormal``), ``Tanh`` (with ``XavierNormal``), and ``GELU`` (with ``XavierNormal``) on the damped sinusoidal function :math:`y(x) = e^{-x}\sin(3\pi x)` over :math:`x \in [0, 2]`:
            ///
            /// <code>
            {
                int nPts = 100;
                ColVec xGrid = Linspace(0.0, 2.0, nPts);
                ColVec yTrue = Exp(-xGrid).Times(Sin(3.0 * pi * xGrid));
                var xTrain = torch.tensor(xGrid.Select(v => (float)v).ToArray(), [nPts, 1]);
                var yTrain = torch.tensor(yTrue.Select(v => (float)v).ToArray(), [nPts, 1]);

                var opts = new TrainSet { Epochs = 800, LearningRate = 0.01, Verbose = false };

                torch.random.manual_seed(7);
                var netRelu = new NeuralNet("ReLUNet", [1, 32, 32, 1], ActivationType.ReLU, WeightInit.KaimingNormal);
                netRelu.Fit(xTrain, yTrain, options: opts);

                torch.random.manual_seed(7);
                var netTanh = new NeuralNet("TanhNet", [1, 32, 32, 1], ActivationType.Tanh, WeightInit.XavierNormal);
                netTanh.Fit(xTrain, yTrain, options: opts);

                torch.random.manual_seed(7);
                var netGelu = new NeuralNet("GELUNet", [1, 32, 32, 1], ActivationType.GELU, WeightInit.XavierNormal);
                netGelu.Fit(xTrain, yTrain, options: opts);

                ColVec EvalNet(NeuralNet m) => xGrid.Select(x => (double)m.Predict([(float)x])[0]).ToArray();
                ColVec pRelu = EvalNet(netRelu), pTanh = EvalNet(netTanh), pGelu = EvalNet(netGelu);

                Console.WriteLine($"ReLU RMSE : {Sqrt((pRelu - yTrue).SumSq() / nPts):E3}");
                Console.WriteLine($"Tanh RMSE : {Sqrt((pTanh - yTrue).SumSq() / nPts):E3}");
                Console.WriteLine($"GELU RMSE : {Sqrt((pGelu - yTrue).SumSq() / nPts):E3}");

                Plot(xGrid, yTrue, "k-", Linewidth: 2); HoldOn();
                Plot(xGrid, pRelu, "r:", Linewidth: 2);
                Plot(xGrid, pTanh, "b--", Linewidth: 2);
                Plot(xGrid, pGelu, "g-.", Linewidth: 2); GridOn(); HoldOff();
                Xlabel("x"); Ylabel("y(x)");
                Title("Effect of Activation Function on Smooth Function Approximation");
                Legend(["True", "ReLU", "Tanh", "GELU"], UpperRight);
                SaveAs("NN_Activation_Comparison.png");
                CloseFig();
            }
            /// </code>
            /// </example>
            ///
            /// <example 3> Custom Loss Functions: Robust Pseudo-Huber Regression Against Outliers
            /// Standard MSE squares large residuals, pulling the trained network toward corrupted measurements. Pass a differentiable **Pseudo-Huber** ``customLoss`` delegate :math:`\mathcal{L}_\delta(r) = \delta^2\left(\sqrt{1 + (r/\delta)^2} - 1\right)` to ``Fit`` to recover the true curve despite severe outlier spikes:
            ///
            /// <code>
            {
                int nPts = 80;
                ColVec xGrid = Linspace(-1.0, 1.0, nPts);
                ColVec yClean = Cos(pi * xGrid) + 0.5 * xGrid;
                ColVec yCorrupt = yClean.Duplicate();

                // Inject six large measurement outliers
                int[] outlierIdx = [8, 19, 31, 44, 57, 68];
                double[] spikes = [3.5, -4.0, 3.8, -3.2, 4.2, -3.6];
                for (int k = 0; k < outlierIdx.Length; k++)
                    yCorrupt[outlierIdx[k]] += spikes[k];

                var xTrain = torch.tensor(xGrid.Select(v => (float)v).ToArray(), [nPts, 1]);
                var yTrain = torch.tensor(yCorrupt.Select(v => (float)v).ToArray(), [nPts, 1]);
                var opts = new TrainSet { Epochs = 1000, LearningRate = 0.01, Verbose = false };

                // 1. Default MSE loss
                torch.random.manual_seed(12);
                var netMse = new NeuralNet("MseNet", [1, 32, 32, 1], ActivationType.Tanh, WeightInit.XavierNormal);
                netMse.Fit(xTrain, yTrain, options: opts);

                // 2. Custom Pseudo-Huber robust loss
                float delta = 0.25f;
                Func<torch.Tensor, torch.Tensor, torch.Tensor> huberLoss = (pred, target) =>
                {
                    var r = pred - target;
                    return (delta * delta * (torch.sqrt(1.0f + (r / delta).pow(2)) - 1.0f)).mean();
                };

                torch.random.manual_seed(12);
                var netHuber = new NeuralNet("HuberNet", [1, 32, 32, 1], ActivationType.Tanh, WeightInit.XavierNormal);
                netHuber.Fit(xTrain, yTrain, customLoss: huberLoss, options: opts);

                ColVec predMse = xGrid.Select(x => (double)netMse.Predict([(float)x])[0]).ToArray();
                ColVec predHuber = xGrid.Select(x => (double)netHuber.Predict([(float)x])[0]).ToArray();
                Console.WriteLine($"MSE Net RMSE vs. clean truth   : {Sqrt((predMse - yClean).SumSq() / nPts):E3}");
                Console.WriteLine($"Huber Net RMSE vs. clean truth : {Sqrt((predHuber - yClean).SumSq() / nPts):E3}");

                Scatter(xGrid, yCorrupt, "ok", 5); HoldOn();
                Plot(xGrid, yClean, "k--", Linewidth: 2);
                Plot(xGrid, predMse, "r-", Linewidth: 2);
                Plot(xGrid, predHuber, "b-", Linewidth: 2); GridOn(); HoldOff();
                Axis([-1.0, 1.0, -4.5, 5.0]);
                Xlabel("x"); Ylabel("y");
                Title("MSE vs. Custom Pseudo-Huber Loss Under Outliers");
                Legend(["Corrupted Data", "Clean Truth", "MSE Net", "Pseudo-Huber Net"], UpperRight);
                SaveAs("NN_Custom_Huber_Loss.png");
                CloseFig();
            }
            /// </code>
            /// </example>
            ///
            /// <example 4> Multi-Input Surrogate Modeling of a 2D Engineering Response Surface
            /// Train a two-input network ``[2, 48, 48, 1]`` with ``GELU`` activations on a coarse :math:`15 \times 15` design grid to build a fast continuous surrogate of :math:`z(x, y) = \sin(\pi x)\cos(\pi y) + 0.25(x^2 - y^2)` over :math:`[-1, 1]^2`:
            ///
            /// <code>
            {
                torch.random.manual_seed(99);
                int nx = 15, ny = 15, nTotal = nx * ny;
                ColVec xv = Linspace(-1.0, 1.0, nx);
                RowVec yv = Linspace(-1.0, 1.0, ny);
                var (Xg, Yg) = Meshgrid(xv, yv);

                float[] xyIn = new float[nTotal * 2];
                float[] zOut = new float[nTotal];
                int idx = 0;
                for (int i = 0; i < nx; i++)
                {
                    for (int j = 0; j < ny; j++)
                    {
                        double x = Xg[i, j], y = Yg[i, j];
                        xyIn[2 * idx] = (float)x;
                        xyIn[2 * idx + 1] = (float)y;
                        zOut[idx] = (float)(Sin(pi * x) * Cos(pi * y) + 0.25 * (x * x - y * y));
                        idx++;
                    }
                }

                var xTrain = torch.tensor(xyIn, [nTotal, 2]);
                var yTrain = torch.tensor(zOut, [nTotal, 1]);

                var net2d = new NeuralNet("SurfaceNet", [2, 48, 48, 1], ActivationType.GELU, WeightInit.XavierNormal);
                net2d.Fit(xTrain, yTrain, options: new TrainSet { Epochs = 1000, LearningRate = 0.008, Verbose = false });

                // Validate on a finer 40 x 40 grid
                int nv = 40;
                ColVec xv2 = Linspace(-1.0, 1.0, nv);
                RowVec yv2 = Linspace(-1.0, 1.0, nv);
                var (Xv, Yv) = Meshgrid(xv2, yv2);
                Matrix Ztrue = Zeros(nv, nv), Zpred = Zeros(nv, nv);
                for (int i = 0; i < nv; i++)
                {
                    for (int j = 0; j < nv; j++)
                    {
                        double x = Xv[i, j], y = Yv[i, j];
                        Ztrue[i, j] = Sin(pi * x) * Cos(pi * y) + 0.25 * (x * x - y * y);
                        Zpred[i, j] = net2d.Predict([(float)x, (float)y])[0];
                    }
                }

                double rmse2d = (Zpred - Ztrue).Norm() / Sqrt(nv * nv);
                Console.WriteLine($"2D Surrogate Validation RMSE (40x40 grid): {rmse2d:E3}");

                Figure(1100, 480);
                Subplot(1, 2, 0);
                Contourf(Xv, Yv, Ztrue, 16);
                Xlabel("x"); Ylabel("y"); Title("Exact Surface z(x, y)");

                Subplot(1, 2, 1);
                Contourf(Xv, Yv, Zpred, 16);
                Xlabel("x"); Ylabel("y"); Title("NeuralNet Surrogate Prediction");
                SaveAs("NN_2D_Surrogate_Surface.png", 1100, 480);
                CloseFig();
            }
            /// </code>
            /// </example>
            ///
            /// </BookContent>
        }
    }
}
