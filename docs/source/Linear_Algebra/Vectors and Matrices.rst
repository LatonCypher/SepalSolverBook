Vectors and Matrices
====================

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
      0.0412    0.0534    0.0523    0.5987    0.2284    0.7378    0.8172
   
   C = 
      0.5876
      0.1461
      0.4147
      0.4128
      0.3387
   
   M = 
      0.6446    0.7220    0.6756    0.2135    0.6279    0.2704    0.3385
      0.1958    0.0624    0.4219    0.1156    0.6158    0.2482    0.6973
      0.6826    0.9697    0.5055    0.0998    0.2733    0.3688    0.5702
      0.2955    0.5536    0.4734    0.7267    0.3118    0.7262    0.5364
      0.6358    0.0878    0.4190    0.2377    0.0497    0.6258    0.0276
      0.4924    0.8216    0.9381    0.9926    0.8203    0.6477    0.9018
      0.8447    0.6585    0.1762    0.8413    0.9825    0.2664    0.4365
      0.2467    0.8782    0.7137    0.5013    0.8792    0.2547    0.9519
   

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
      0.6887    0.5259    0.6940    0.5542
   
   R2 = 
      0.3954    0.6671    0.8636    0.3220    0.3795
   
   R3 = 
      0.6887    0.5259    0.6940    0.5542    0.3954    0.6671    0.8636    0.3220    0.3795
   
   C1 = 
      0.0106
      0.9305
      0.7457
      0.0136
      0.5327
      0.5564
      0.6070
      0.7210
      0.0805
      0.0379
   
   C2 = 
      0.6914
      0.0099
      0.0161
      0.3488
      0.4765
      0.7465
      0.0592
      0.1267
      0.0197
      0.6125
   
   M = 
      0.0106    0.6914
      0.9305    0.0099
      0.7457    0.0161
      0.0136    0.3488
      0.5327    0.4765
      0.5564    0.7465
      0.6070    0.0592
      0.7210    0.1267
      0.0805    0.0197
      0.0379    0.6125
   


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
      0.2126    0.7613    0.0935    0.7821
   
   R2 = 
      0.4614    0.0525    0.8208    0.3795
   
   M = 
      0.2126    0.7613    0.0935    0.7821
      0.4614    0.0525    0.8208    0.3795
   
   C1 = 
      0.4052
      0.0574
      0.0178
      0.8146
      0.4370
      0.5928
      0.3110
      0.2166
      0.8869
      0.2613
   
   C2 = 
      0.6836
      0.4432
   
   C3 = 
      0.4052
      0.0574
      0.0178
      0.8146
      0.4370
      0.5928
      0.3110
      0.2166
      0.8869
      0.2613
      0.6836
      0.4432
   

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
      0.7447    0.4845    0.3616    0.7698    0.5040    0.3591    0.7064
   
   C = 
      0.7764
      0.2406
      0.5969
      0.9416
      0.6416
   
   M = 
      0.5069    0.7954    0.0751    0.0094    0.9676    0.8839    0.4600
      0.8251    0.5474    0.3361    0.6037    0.5264    0.0945    0.7127
      0.9189    0.7517    0.4285    0.3029    0.5323    0.8108    0.9580
      0.0771    0.7945    0.3946    0.5605    0.5962    0.6332    0.0576
      0.5790    0.9164    0.0704    0.3524    0.3937    0.5304    0.8603
      0.5447    0.2909    0.9738    0.4761    0.6682    0.1572    0.3449
      0.8736    0.7855    0.7479    0.2934    0.3633    0.9629    0.7597
      0.3043    0.4161    0.7621    0.4941    0.5784    0.4456    0.9031
   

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
      0.9016    0.3544    0.3387    0.8825
   
   R2 = 
      0.3560    0.4201    0.3093    0.1070    0.0776
   
   R3 = 
      0.9016    0.3544    0.3387    0.8825    0.3560    0.4201    0.3093    0.1070    0.0776
   
   C1 = 
      0.9441
      0.9588
      0.7856
      0.8248
      0.0436
      0.9013
      0.6274
      0.7617
      0.4929
      0.8697
   
   C2 = 
      0.5462
      0.0507
      0.4303
      0.1192
      0.7655
      0.5495
      0.9474
      0.5680
      0.6232
      0.4010
   
   M = 
      0.9441    0.5462
      0.9588    0.0507
      0.7856    0.4303
      0.8248    0.1192
      0.0436    0.7655
      0.9013    0.5495
      0.6274    0.9474
      0.7617    0.5680
      0.4929    0.6232
      0.8697    0.4010
   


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
      0.6926    0.4140    0.6987    0.9140
   
   R2 = 
      0.6594    0.4296    0.5325    0.1941
   
   M = 
      0.6926    0.4140    0.6987    0.9140
      0.6594    0.4296    0.5325    0.1941
   
   C1 = 
      0.6311
      0.2338
      0.5270
      0.1102
      0.2571
      0.4585
      0.8792
      0.3534
      0.4690
      0.8909
   
   C2 = 
      0.7897
      0.5242
   
   C3 = 
      0.6311
      0.2338
      0.5270
      0.1102
      0.2571
      0.4585
      0.8792
      0.3534
      0.4690
      0.8909
      0.7897
      0.5242
   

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
   

