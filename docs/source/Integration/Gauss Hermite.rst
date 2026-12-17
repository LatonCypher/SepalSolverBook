Gauss Hermite
=============


Gauss-Hermite Quadrature is a numerical integration technique tailored for evaluating definite integrals over the entire real line :math:`(-\infty, \infty)` with a Gaussian exponential decay weight function.
Rather than truncating infinite limits artificially, Gauss-Hermite quadrature places evaluation nodes strategically around the origin where the Gaussian bell curve concentrates its mass.

Mathematical Foundation
To evaluate an integral weighted by :math:`e^{-x^2}` over :math:`(-\infty, \infty)`:

.. math::

   \int_{-\infty}^{\infty} e^{-x^2} f(x) \, dx \approx \sum_{i=1}^{n} w_i f(x_i)


The nodes :math:`x_i` are chosen as the roots of the physicists' :math:`n`-th degree Hermite polynomial :math:`H_n(x)`.
The corresponding weights :math:`w_i` are given by:

.. math::

   w_i = \frac{2^{n-1} n! \sqrt{\pi}}{n^2 [H_{n-1}(x_i)]^2}


An :math:`n`-point Gauss-Hermite rule integrates polynomials :math:`f(x)` of degree up to :math:`2n - 1` exactly when weighted by :math:`e^{-x^2}`.

General Normal Distribution Transformation
For expectations with respect to a general normal distribution :math:`X \sim \mathcal{N}(\mu, \sigma^2)`, apply the change of variables :math:`x = \mu + \sqrt{2}\sigma t` (:math:`dx = \sqrt{2}\sigma \, dt`):

.. math::

   \frac{1}{\sqrt{2\pi}\sigma} \int_{-\infty}^{\infty} g(x) e^{-\frac{(x - \mu)^2}{2\sigma^2}} \, dx = \frac{1}{\sqrt{\pi}} \int_{-\infty}^{\infty} e^{-t^2} g(\mu + \sqrt{2}\sigma t) \, dt \approx \frac{1}{\sqrt{\pi}} \sum_{i=1}^{n} w_i g(\mu + \sqrt{2}\sigma x_i)


---

Applied Examples
^^^^^^^^^^^^^^^^


.. admonition:: Example 1 :  Gaussian Normalization Integral

   Evaluate
   
   .. math::
   
      \int_{-\infty}^{\infty} e^{-x^2} \, dx
   
   
   
   .. code-block:: csharp
   
      var I = GaussHer(x => 1.0);
      Console.WriteLine($"I = {I:F6}");
   
   
   

Ouput

   
   .. terminal::
   
      I = 1.772454
   
   Exact Analytical Result:
   
   .. math::
   
      \sqrt{\pi} \approx 1.772454
   


.. admonition:: Example 2 :  Even-Order Polynomial Moment

   Evaluate
   
   .. math::
   
      \int_{-\infty}^{\infty} e^{-x^2} x^4 \, dx
   
   
   
   .. code-block:: csharp
   
      var I = GaussHer(x => Pow(x, 4));
      Console.WriteLine($"I = {I:F6}");
   
   
   

Ouput

   
   .. terminal::
   
      I = 1.329340
   
   Exact Analytical Result:
   
   .. math::
   
      \Gamma\left(\frac{5}{2}\right) = \frac{3\sqrt{\pi}}{4} \approx 1.329340
   
   
   Odd powers of :math:`x` integrate to zero by symmetry, whereas even powers yield exact half-integer Gamma values.


.. admonition:: Example 3 :  Oscillatory Gaussian Wave Packet

   Evaluate
   
   .. math::
   
      \int_{-\infty}^{\infty} e^{-x^2} \cos(2x) \, dx
   
   
   
   .. code-block:: csharp
   
      var I = GaussHer(x => Cos(2 * x));
      Console.WriteLine($"I = {I:F6}");
   
   
   

Ouput

   
   .. terminal::
   
      I = 0.652049
   
   Exact Analytical Result:
   
   .. math::
   
      \sqrt{\pi} e^{-1} \approx 0.652049
   
   
   Frequently encountered in Fourier transforms of Gaussian wave packets in quantum mechanics and signal processing.


.. admonition:: Example 4 :  Standard Normal Fourth Moment (Kurtosis)

   Evaluate the fourth central moment of a standard normal variable :math:`Z \sim \mathcal{N}(0, 1)` using :math:`z = \sqrt{2}\,x`:
   
   .. math::
   
      \mathbb{E}[Z^4] = \frac{1}{\sqrt{2\pi}} \int_{-\infty}^{\infty} z^4 e^{-z^2 / 2} \, dz = \frac{1}{\sqrt{\pi}} \int_{-\infty}^{\infty} e^{-x^2} (\sqrt{2}\,x)^4 \, dx
   
   
   
   .. code-block:: csharp
   
      var kurtosis = GaussHer(x => 4.0 * Pow(x, 4)) / Sqrt(pi);
      Console.WriteLine($"Kurtosis = {kurtosis:F4}");
   
   
   

Ouput

   
   .. terminal::
   
      Kurtosis = 3.0000
   
   Exact Analytical Result:
   
   .. math::
   
      \mathbb{E}[Z^4] = 3.0000
   


Gauss-Hermite Quadrature is a numerical integration technique tailored for evaluating definite integrals over the entire real line :math:`(-\infty, \infty)` with a Gaussian exponential decay weight function.
Rather than truncating infinite limits artificially, Gauss-Hermite quadrature places evaluation nodes strategically around the origin where the Gaussian bell curve concentrates its mass.

Mathematical Foundation
To evaluate an integral weighted by :math:`e^{-x^2}` over :math:`(-\infty, \infty)`:

.. math::

   \int_{-\infty}^{\infty} e^{-x^2} f(x) \, dx \approx \sum_{i=1}^{n} w_i f(x_i)


The nodes :math:`x_i` are chosen as the roots of the physicists' :math:`n`-th degree Hermite polynomial :math:`H_n(x)`.
The corresponding weights :math:`w_i` are given by:

.. math::

   w_i = \frac{2^{n-1} n! \sqrt{\pi}}{n^2 [H_{n-1}(x_i)]^2}


An :math:`n`-point Gauss-Hermite rule integrates polynomials :math:`f(x)` of degree up to :math:`2n - 1` exactly when weighted by :math:`e^{-x^2}`.

General Normal Distribution Transformation
For expectations with respect to a general normal distribution :math:`X \sim \mathcal{N}(\mu, \sigma^2)`, apply the change of variables :math:`x = \mu + \sqrt{2}\sigma t` (:math:`dx = \sqrt{2}\sigma \, dt`):

.. math::

   \frac{1}{\sqrt{2\pi}\sigma} \int_{-\infty}^{\infty} g(x) e^{-\frac{(x - \mu)^2}{2\sigma^2}} \, dx = \frac{1}{\sqrt{\pi}} \int_{-\infty}^{\infty} e^{-t^2} g(\mu + \sqrt{2}\sigma t) \, dt \approx \frac{1}{\sqrt{\pi}} \sum_{i=1}^{n} w_i g(\mu + \sqrt{2}\sigma x_i)


---

Applied Examples
^^^^^^^^^^^^^^^^


.. admonition:: Example 1 :  Gaussian Normalization Integral

   Evaluate
   
   .. math::
   
      \int_{-\infty}^{\infty} e^{-x^2} \, dx
   
   
   
   .. code-block:: csharp
   
      var I = GaussHer(x => 1.0);
      Console.WriteLine($"I = {I:F6}");
   
   
   

Ouput

   
   .. terminal::
   
      I = 1.772454
   
   Exact Analytical Result:
   
   .. math::
   
      \sqrt{\pi} \approx 1.772454
   


.. admonition:: Example 2 :  Even-Order Polynomial Moment

   Evaluate
   
   .. math::
   
      \int_{-\infty}^{\infty} e^{-x^2} x^4 \, dx
   
   
   
   .. code-block:: csharp
   
      var I = GaussHer(x => Pow(x, 4));
      Console.WriteLine($"I = {I:F6}");
   
   
   

Ouput

   
   .. terminal::
   
      I = 1.329340
   
   Exact Analytical Result:
   
   .. math::
   
      \Gamma\left(\frac{5}{2}\right) = \frac{3\sqrt{\pi}}{4} \approx 1.329340
   
   
   Odd powers of :math:`x` integrate to zero by symmetry, whereas even powers yield exact half-integer Gamma values.


.. admonition:: Example 3 :  Oscillatory Gaussian Wave Packet

   Evaluate
   
   .. math::
   
      \int_{-\infty}^{\infty} e^{-x^2} \cos(2x) \, dx
   
   
   
   .. code-block:: csharp
   
      var I = GaussHer(x => Cos(2 * x));
      Console.WriteLine($"I = {I:F6}");
   
   
   

Ouput

   
   .. terminal::
   
      I = 0.652049
   
   Exact Analytical Result:
   
   .. math::
   
      \sqrt{\pi} e^{-1} \approx 0.652049
   
   
   Frequently encountered in Fourier transforms of Gaussian wave packets in quantum mechanics and signal processing.


.. admonition:: Example 4 :  Standard Normal Fourth Moment (Kurtosis)

   Evaluate the fourth central moment of a standard normal variable :math:`Z \sim \mathcal{N}(0, 1)` using :math:`z = \sqrt{2}\,x`:
   
   .. math::
   
      \mathbb{E}[Z^4] = \frac{1}{\sqrt{2\pi}} \int_{-\infty}^{\infty} z^4 e^{-z^2 / 2} \, dz = \frac{1}{\sqrt{\pi}} \int_{-\infty}^{\infty} e^{-x^2} (\sqrt{2}\,x)^4 \, dx
   
   
   
   .. code-block:: csharp
   
      var kurtosis = GaussHer(x => 4.0 * Pow(x, 4)) / Sqrt(pi);
      Console.WriteLine($"Kurtosis = {kurtosis:F4}");
   
   
   

Ouput

   
   .. terminal::
   
      Kurtosis = 3.0000
   
   Exact Analytical Result:
   
   .. math::
   
      \mathbb{E}[Z^4] = 3.0000
   

