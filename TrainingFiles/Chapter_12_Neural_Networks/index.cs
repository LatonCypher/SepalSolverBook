

namespace ConsoleApp1.TrainingFiles.Chapter_12_Neural_Networks
{
    internal class Index
    {
        public static void Run()
        {
            /// <BookContent>
            /// Neural networks have transformed scientific computing by providing flexible, mesh-free universal function approximators capable of learning complex nonlinear mappings directly from data. Powered by automatic differentiation and modern gradient-based optimizers, feedforward architectures seamlessly complement classical numerical methods in surrogate modeling, sensor regression, and high-dimensional approximation.
            ///
            /// Even more powerfully for engineering and physics, **Physics-Informed Neural Networks (PINNs)** embed governing differential equations, initial conditions, and boundary conditions directly into the training loss function. Rather than relying solely on large labeled datasets, a PINN leverages exact automatic differentiation with respect to spatial and temporal coordinates to enforce conservation laws and differential operators across the entire domain.
            ///
            /// In this chapter, we introduce SepalSolver's ``NeuralNet`` framework backed by TorchSharp. We begin by constructing, configuring, and training multilayer perceptrons with selectable activation functions (``ActivationType``), weight initialization schemes (``WeightInit``), and custom loss functions via ``Fit`` and ``TrainSet``. We then develop end-to-end PINN workflows using ``NeuralNet.ComputeGrad``, ``FitPINN`` (Adam), and ``FitPINN_LBFGS`` (quasi-Newton L-BFGS fine-tuning) to solve boundary value problems, stiff oscillators, and time-dependent partial differential equations.
            /// </BookContent>
        }
    }
}
