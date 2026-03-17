/*
 Matrices
 
 Create a program that demonstrates matrix operations in C#:
 - Create and initialize 2D arrays (matrices) with random binary values (0 or 1)
 - Display matrices in a formatted output
 - Perform matrix multiplication with two different orderings
 
 Create two matrices:
 - Matrix a: 4×5 (n × m)
 - Matrix b: 5×4 (m × n)
 
 Perform two matrix multiplications:
 - c = a × b, resulting in a 4×4 matrix
 - d = b × a, resulting in a 5×5 matrix
 
 Demonstrate that matrix multiplication is not commutative (a × b ≠ b × a).
 */

// Define dimensions: 4 rows by 5 columns
int n = 4, m = 5;
// Initialize two 2D arrays (matrices) with dimensions n x m
int[,] a = new int[n, m];
int[,] b = new int[m, n]; // b is now m × n (5 × 4)
// Create a random number generator object to populate the matrices with values
Random random = new Random();
// Fill matrices a and b with random binary values (0 or 1)
for (int i = 0; i < n; i++)
  for (int j = 0; j < m; j++)
  { 
    a[i, j] = random.Next(2);
  }
// Fill matrix b with random binary values
for (int i = 0; i < m; i++)
  for (int j = 0; j < n; j++)
  { 
    b[i, j] = random.Next(2);
  }

// Display matrix a
DisplayMatrix(a, "a");

// Display matrix b
DisplayMatrix(b, "b");

// Perform matrix multiplication: c = a × b
// Initialize result matrix with correct dimensions
int[,] c = new int[n, n]; // c is now n x n (4 × 4)

// Matrix multiplication: a(n×m) × b(m×n) = c(n×n)
for (int i = 0; i < n; i++)
{
  for (int j = 0; j < n; j++)
  {
    c[i, j] = 0;
    for (int k = 0; k < m; k++) 
    {
      c[i, j] += a[i, k] * b[k, j];
    }
  }
}

// Display matrix c
DisplayMatrix(c, "c");
  
// Perform matrix multiplication: d = b × a
// Initialize result matrix with correct dimensions
int[,] d = new int[m, m]; // d is now m x m (5 × 5)

// Matrix multiplication: b(m×n) × a(n×m) = d(m×m)
for (int i = 0; i < m; i++)
{
  for (int j = 0; j < m; j++)
  {
    d[i, j] = 0;
    for (int k = 0; k < n; k++) 
    {
      d[i, j] += b[i, k] * a[k, j];
    }
  }
}
    
// Display matrix d
DisplayMatrix(d, "d");

/// <summary>
/// Displays a 2D integer matrix to the console with a specified name.
/// Each row is printed on a separate line with comma-separated values.
/// </summary>
/// <param name="matrix">The 2D integer array to display.</param>
/// <param name="name">The name/label to display above the matrix.</param>
/// <remarks>
/// The matrix is displayed with the following format:
/// - The matrix name is printed on its own line
/// - Each row contains comma-separated values
/// - No trailing comma after the last element in each row
/// </remarks>
static void DisplayMatrix(int[,] matrix, string name)
{
  int rows = matrix.GetLength(0);
  int cols = matrix.GetLength(1);

  Console.WriteLine($"\n{name}:");
  for (int i = 0; i < rows; i++)
  {
    string row = "";
    // Build comma-separated string for all elements except the last
    for (int j = 0; j < cols - 1; j++)
    {
      row += matrix[i, j] + ", ";
    }
    // Add the last element without a trailing comma
    row += matrix[i, cols - 1];
    Console.WriteLine(row);
  }
}