Vectors and Matrices
********************

Vectors and Matrices are fundamental to Linear Algebra. SepalSolver provides three array types: ``RowVec``, ``ColVec`` and ``Matrix``. ``RowVec`` and ``ColVec`` are 1D arrays while ``Matrix`` is a 2D array. 

Creating Vectors and Matrices
-----------------------------


.. code-block:: csharp

   // Row vector
   RowVec R = new double[] { 5, 6, 7, 1 };
   Console.WriteLine($"R = {R}");

   // Column vector
   ColVec C = new double[] { 8, 3, 4, 2, 7 };
   Console.WriteLine($"C = {C}");

   // Matrix
   Matrix M = new double[,] 
   {
       {5, -2, 3, 7 },
       {2, 1, -7, 3 },
       {4, 8, 9, 1 },
       {0, 5, -6, -3 }
   };
   Console.WriteLine($"M = {M}");




Ouput


.. terminal::

   R = 
    5   6   7   1 
   
   C = 
    8 
    3 
    4 
    2 
    7 
   
   M = 
    5  -2   3   7 
    2   1  -7   3 
    4   8   9   1 
    0   5  -6  -3 
   


Vectors and Matrices can also be initialized using random
---------------------------------------------------------

.. code-block:: csharp

   // Row vector
   RowVec R = Rand(7);
   Console.WriteLine($"R = {R}");

   // Column vector
   ColVec C = Rand(5);
   Console.WriteLine($"C = {C}");

   // Matrix
   Matrix M = Rand(8, 7);
   Console.WriteLine($"M = {M}");




Ouput


.. terminal::

   R = 
      0.5901    0.1290    0.3182    0.3008    0.0913    0.6694    0.3288
   
   C = 
      0.7666
      0.0885
      0.4593
      0.2226
      0.9425
   
   M = 
      0.6439    0.4397    0.3820    0.4200    0.4286    0.9311    0.4296
      0.2859    0.7687    0.3331    0.3216    0.2714    0.0595    0.6988
      0.3673    0.3270    0.7058    0.6843    0.6945    0.7323    0.8841
      0.6265    0.1220    0.9185    0.5002    0.8403    0.4811    0.1697
      0.3408    0.9375    0.4265    0.9022    0.8394    0.0077    0.9552
      0.1798    0.7868    0.4703    0.5249    0.5170    0.5767    0.9284
      0.9861    0.0826    0.9724    0.1223    0.1938    0.3110    0.1523
      0.3618    0.6702    0.5047    0.5487    0.8612    0.6714    0.3874
   

Vectors can be initialized using Zeros, Ones, Eye etc
-----------------------------------------------------

.. code-block:: csharp

   // Row vector
   RowVec R = Zeros(7);
   Console.WriteLine($"R = {R}");

   // Column vector
   ColVec C = Ones(5);
   Console.WriteLine($"C = {C}");

   // Matrix
   Matrix M = Eye(7, 7);
   Console.WriteLine($"M = {M}");




Ouput


.. terminal::

   R = 
    0   0   0   0   0   0   0 
   
   C = 
    1 
    1 
    1 
    1 
    1 
   
   M = 
    1   0   0   0   0   0   0 
    0   1   0   0   0   0   0 
    0   0   1   0   0   0   0 
    0   0   0   1   0   0   0 
    0   0   0   0   1   0   0 
    0   0   0   0   0   1   0 
    0   0   0   0   0   0   1 
   

Vectors and Matrices can be concatenated
----------------------------------------

.. code-block:: csharp

   RowVec R1 = Rand(4);
   Console.WriteLine($"R1 = {R1}");
   RowVec R2 = Rand(5);
   Console.WriteLine($"R2 = {R2}");

   // Horizontal concatenation
   RowVec R3 = Hcat(R1, R2);
   Console.WriteLine($"R3 = {R3}");

   ColVec C1 = Rand(10);
   Console.WriteLine($"C1 = {C1}");
   ColVec C2 = Rand(10);
   Console.WriteLine($"C2 = {C2}");

   // Horizontal concatenation
   Matrix M = Hcat(C1, C2);
   Console.WriteLine($"M = {M}");




Ouput


.. terminal::

   R1 = 
      0.5623    0.4400    0.3290    0.6055
   
   R2 = 
      0.4428    0.6710    0.4940    0.3841    0.4251
   
   R3 = 
      0.5623    0.4400    0.3290    0.6055    0.4428    0.6710    0.4940    0.3841    0.4251
   
   C1 = 
      0.8366
      0.5367
      0.2871
      0.6155
      0.0676
      0.0666
      0.7960
      0.3784
      0.3795
      0.6004
   
   C2 = 
      0.0086
      0.7960
      0.6066
      0.2769
      0.0759
      0.3956
      0.3686
      0.6749
      0.9058
      0.2406
   
   M = 
      0.8366    0.0086
      0.5367    0.7960
      0.2871    0.6066
      0.6155    0.2769
      0.0676    0.0759
      0.0666    0.3956
      0.7960    0.3686
      0.3784    0.6749
      0.3795    0.9058
      0.6004    0.2406
   


Vertical Concatenation
----------------------

.. code-block:: csharp

   RowVec R1 = Rand(4);
   Console.WriteLine($"R1 = {R1}");
   RowVec R2 = Rand(4);
   Console.WriteLine($"R2 = {R2}");

   // Vertical concatenation
   Matrix M = Vcat(R1, R2);
   Console.WriteLine($"M = {M}");

   ColVec C1 = Rand(10);
   Console.WriteLine($"C1 = {C1}");
   ColVec C2 = Rand(2);
   Console.WriteLine($"C2 = {C2}");

   // Vertical concatenation
   ColVec C3 = Vcat(C1, C2);
   Console.WriteLine($"C3 = {C3}");




Ouput


.. terminal::

   R1 = 
      0.3864    0.6836    0.8125    0.2120
   
   R2 = 
      0.1904    0.3926    0.7255    0.1621
   
   M = 
      0.3864    0.6836    0.8125    0.2120
      0.1904    0.3926    0.7255    0.1621
   
   C1 = 
      0.3174
      0.4550
      0.7958
      0.4575
      0.1550
      0.2153
      0.5889
      0.7647
      0.0928
      0.0606
   
   C2 = 
      0.4856
      0.8133
   
   C3 = 
      0.3174
      0.4550
      0.7958
      0.4575
      0.1550
      0.2153
      0.5889
      0.7647
      0.0928
      0.0606
      0.4856
      0.8133
   

Flipping a Matrix
-----------------
We can flip a Matrix vertically (flipud) or horizontally (fliplr). 


.. code-block:: csharp


   Matrix M = new double[,]
   {
       {5, -2, 3, 7 },
       {2, 1, -7, 3 },
       {4, 8, 9, 1 },
       {0, 5, -6, -3 }
   };
   Console.WriteLine($"M = {M}");
   Console.WriteLine($"Flipud(M) = {Flipud(M)}");
   Console.WriteLine($"Fliplr(M) = {Fliplr(M)}");




Ouput


.. terminal::

   M = 
    5  -2   3   7 
    2   1  -7   3 
    4   8   9   1 
    0   5  -6  -3 
   
   Flipud(M) = 
    0   5  -6  -3 
    4   8   9   1 
    2   1  -7   3 
    5  -2   3   7 
   
   Fliplr(M) = 
    7   3  -2   5 
    3  -7   1   2 
    1   9   8   4 
   -3  -6   5   0 
   

Extract a Triangular Portion of Matrix
--------------------------------------

.. code-block:: csharp

   Matrix M = new double[,]
   {
       {5, -2, 3, 7 },
       {2, 1, -7, 3 },
       {4, 8, 9, 1 },
       {0, 5, -6, -3 }
   };

   Console.WriteLine($"Triu(M) = {Triu(M)}");
   Console.WriteLine($"Tril(M) = {Tril(M)}");





Ouput


.. terminal::

   Triu(M) = 
    5  -2   3   7 
    0   1  -7   3 
    0   0   9   1 
    0   0   0  -3 
   
   Tril(M) = 
    5   0   0   0 
    2   1   0   0 
    4   8   9   0 
    0   5  -6  -3 
   

