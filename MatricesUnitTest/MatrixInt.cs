namespace MatricesUnitTest;

public class MatrixInt
{
    private readonly int[,] _matrix;

    public MatrixInt(int lines, int columns) {
        _matrix = new int[lines , columns];
        NbLines = lines;
        NbColumns = columns;
    }
    
    public MatrixInt(int[,] ints) {
        NbLines = ints.GetLength(0);
        NbColumns = ints.GetLength(1);
        _matrix = new int[NbLines, NbColumns];
        for (int i = 0; i < NbLines; i++) {
            for (int j = 0; j < NbColumns; j++) {
                _matrix[i, j] = ints[i, j];
            }
        }
    }
    
    public MatrixInt(MatrixInt matrix) {
        NbLines = matrix.NbLines;
        NbColumns = matrix.NbColumns;
        _matrix = new int[NbLines, NbColumns];
        for (int i = 0; i < NbLines; i++) {
            for (int j = 0; j < NbColumns; j++) {
                _matrix[i, j] = matrix[i, j];
            }
        }
    }

    public static MatrixInt Identity(int i) {
        MatrixInt identity = new MatrixInt(i, i);
        for (int j = 0; j < i; j++) {
            identity[j, j] = 1;
        }
        return identity;
    }

    public int NbLines { get; }
    public int NbColumns { get; }

    public int[,] ToArray2D() {
        return _matrix;
    }

    public int this[int i, int j]
    {
        get => _matrix[i, j];
        set => _matrix[i, j] = value;
    }

    public bool IsIdentity() {
        return this == Identity(NbLines);
    }
    
    public MatrixInt Transpose() {
        MatrixInt transposed = new MatrixInt(NbColumns, NbLines);
        for (int i = 0; i < NbLines; i++) {
            for (int j = 0; j < NbColumns; j++) {
                transposed[j, i] = this[i, j];
            }
        }
        return transposed;
    }
    
    public static MatrixInt Transpose(MatrixInt m) {
        return m.Transpose();
    }
    
    public MatrixInt Multiply(int k) {
        for (int i = 0; i < NbLines; i++) {
            for (int j = 0; j < NbColumns; j++) {
                this[i, j] = k * this[i, j];
            }
        }
        return this;
    }
    
    public MatrixInt Multiply(MatrixInt m) {
        if (NbColumns != m.NbLines) {
            throw new MatrixMultiplyException();
        }
        MatrixInt result = new MatrixInt(this.NbLines, m.NbColumns);
        for (int i = 0; i < result.NbLines; i++) {
            for (int j = 0; j < result.NbColumns; j++) {
                int s = 0;
                for (int k = 0; k < NbColumns; k++) {
                    s += this[i, k] * m[k, j];
                }

                result[i, j] = s;
            }
        }
        return result;
    }
    
    public static MatrixInt Multiply(MatrixInt m1, MatrixInt m2) {
        return m1.Multiply(m2);
    }
    
    public static MatrixInt Multiply(MatrixInt matrixInt, int i) {
        MatrixInt m = new MatrixInt(matrixInt);
        return m.Multiply(i);
    }
    
    public MatrixInt Add(MatrixInt m) {
        if (NbLines != m.NbLines || NbColumns != m.NbColumns) {
            throw new MatrixSumException();
        }
        for (int i = 0; i < NbLines; i++) {
            for (int j = 0; j < NbColumns; j++) {
                this[i, j] += m[i,j];
            }
        }
        return this;
    }
    
    public static MatrixInt Add(MatrixInt m1, MatrixInt m2) {
        MatrixInt m = new MatrixInt(m1);
        return m.Add(m2);
    }

    public static bool operator ==(MatrixInt m1, MatrixInt m2) {
        if (m1.NbColumns != m2.NbColumns) return false;
        if (m1.NbLines != m2.NbLines) return false;
        for (int i = 0; i < m1.NbLines; i++) {
            for (int j = 0; j < m1.NbColumns; j++) {
                if (m1[i, j] != m2[i, j]) return false;
            }
        }
        return true;
    }

    public static bool operator !=(MatrixInt m1, MatrixInt m2) {
        return !(m1 == m2);
    }

    public static MatrixInt operator *(MatrixInt left, int k) {
        return Multiply(left, k);
    }
    
    public static MatrixInt operator *(int k, MatrixInt right) {
        return Multiply(right, k);
    }
    
    public static MatrixInt operator *(MatrixInt left, MatrixInt right) {
        return Multiply(left, right);
    }

    public static MatrixInt operator -(MatrixInt m) {
        return m.Multiply(-1);
    }

    public static MatrixInt operator +(MatrixInt left, MatrixInt right) {
        return Add(left, right);
    }
    
    public static MatrixInt operator -(MatrixInt left, MatrixInt right) {
        return Add(left, -right);
    }
    
    public static MatrixInt GenerateAugmentedMatrix(MatrixInt m1, MatrixInt m2) {
        MatrixInt result = new MatrixInt(m1.NbLines, m1.NbColumns + m2.NbColumns);
        for (int i = 0; i < result.NbLines; i++) {
            for (int j = 0; j < result.NbColumns; j++) {
                if (j < m1.NbColumns) {
                    result[i, j] = m1[i, j];
                }
                else {
                    result[i, j] = m2[i, j-m1.NbColumns];
                }
            }
        }

        return result;
    }
    public (MatrixInt m1, MatrixInt m2) Split(int colindex) {
        MatrixInt m1 = new MatrixInt(NbLines, colindex + 1);
        MatrixInt m2 = new MatrixInt(NbLines, NbColumns - (colindex + 1));
        
        for (int i = 0; i < NbLines; i++) {
            for (int j = 0; j < NbColumns; j++) {
                if (j < m1.NbColumns) {
                    m1[i, j] = this[i, j];
                }
                else {
                    m2[i, j - m1.NbColumns] = this[i, j];
                }
            }
        }

        return (m1, m2);
    }
}
