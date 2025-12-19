using MatricesUnitTest;

namespace Maths_Matrices.Tests;

public class MatrixFloat
{
    private readonly float[,] _matrix;

    public MatrixFloat(int lines, int columns) {
        _matrix = new float[lines , columns];
        NbLines = lines;
        NbColumns = columns;
    }
    
    public MatrixFloat(float[,] ints) {
        NbLines = ints.GetLength(0);
        NbColumns = ints.GetLength(1);
        _matrix = new float[NbLines, NbColumns];
        for (int i = 0; i < NbLines; i++) {
            for (int j = 0; j < NbColumns; j++) {
                _matrix[i, j] = ints[i, j];
            }
        }
    }
    
    public MatrixFloat(MatrixFloat matrix) {
        NbLines = matrix.NbLines;
        NbColumns = matrix.NbColumns;
        _matrix = new float[NbLines, NbColumns];
        for (int i = 0; i < NbLines; i++) {
            for (int j = 0; j < NbColumns; j++) {
                _matrix[i, j] = matrix[i, j];
            }
        }
    }

    public static MatrixFloat Identity(int i) {
        MatrixFloat identity = new MatrixFloat(i, i);
        for (int j = 0; j < i; j++) {
            identity[j, j] = 1;
        }
        return identity;
    }

    public int NbLines { get; }
    public int NbColumns { get; }

    public float[,] ToArray2D() {
        return _matrix;
    }

    public float this[int i, int j]
    {
        get => _matrix[i, j];
        set => _matrix[i, j] = value;
    }

    public bool IsIdentity() {
        return this == Identity(NbLines);
    }
    
    public MatrixFloat Transpose() {
        MatrixFloat transposed = new MatrixFloat(NbColumns, NbLines);
        for (int i = 0; i < NbLines; i++) {
            for (int j = 0; j < NbColumns; j++) {
                transposed[j, i] = this[i, j];
            }
        }
        return transposed;
    }
    
    public static MatrixFloat Transpose(MatrixFloat m) {
        return m.Transpose();
    }
    
    public MatrixFloat Multiply(float k) {
        for (int i = 0; i < NbLines; i++) {
            for (int j = 0; j < NbColumns; j++) {
                this[i, j] = k * this[i, j];
            }
        }
        return this;
    }
    
    public MatrixFloat Multiply(MatrixFloat m) {
        if (NbColumns != m.NbLines) {
            throw new MatrixMultiplyException();
        }
        MatrixFloat result = new MatrixFloat(this.NbLines, m.NbColumns);
        for (int i = 0; i < result.NbLines; i++) {
            for (int j = 0; j < result.NbColumns; j++) {
                float s = 0;
                for (int k = 0; k < NbColumns; k++) {
                    s += this[i, k] * m[k, j];
                }

                result[i, j] = s;
            }
        }
        return result;
    }
    
    public static MatrixFloat Multiply(MatrixFloat m1, MatrixFloat m2) {
        return m1.Multiply(m2);
    }
    
    public static MatrixFloat Multiply(MatrixFloat matrixInt, float i) {
        MatrixFloat m = new MatrixFloat(matrixInt);
        return m.Multiply(i);
    }
    
    public MatrixFloat Add(MatrixFloat m) {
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
    
    public static MatrixFloat Add(MatrixFloat m1, MatrixFloat m2) {
        MatrixFloat m = new MatrixFloat(m1);
        return m.Add(m2);
    }

    public static bool operator ==(MatrixFloat m1, MatrixFloat m2) {
        if (m1.NbColumns != m2.NbColumns) return false;
        if (m1.NbLines != m2.NbLines) return false;
        for (int i = 0; i < m1.NbLines; i++) {
            for (int j = 0; j < m1.NbColumns; j++) {
                if (Math.Abs(m1[i, j] - m2[i, j]) > 0.01d) return false;
            }
        }
        return true;
    }

    public static bool operator !=(MatrixFloat m1, MatrixFloat m2) {
        return !(m1 == m2);
    }

    public static MatrixFloat operator *(MatrixFloat left, float k) {
        return Multiply(left, k);
    }
    
    public static MatrixFloat operator *(float k, MatrixFloat right) {
        return Multiply(right, k);
    }
    
    public static MatrixFloat operator *(MatrixFloat left, MatrixFloat right) {
        return Multiply(left, right);
    }

    public static MatrixFloat operator -(MatrixFloat m) {
        return m.Multiply(-1);
    }

    public static MatrixFloat operator +(MatrixFloat left, MatrixFloat right) {
        return Add(left, right);
    }
    
    public static MatrixFloat operator -(MatrixFloat left, MatrixFloat right) {
        return Add(left, -right);
    }
    
    public static MatrixFloat GenerateAugmentedMatrix(MatrixFloat m1, MatrixFloat m2) {
        MatrixFloat result = new MatrixFloat(m1.NbLines, m1.NbColumns + m2.NbColumns);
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
    public (MatrixFloat m1, MatrixFloat m2) Split(int colindex) {
        MatrixFloat m1 = new MatrixFloat(NbLines, colindex + 1);
        MatrixFloat m2 = new MatrixFloat(NbLines, NbColumns - (colindex + 1));
        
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
    
    public MatrixFloat InvertByRowReduction() {
        (MatrixFloat a, MatrixFloat inverse) = MatrixRowReductionAlgorithm.Apply(this, Identity(NbLines));
        if (a != Identity(NbLines)) throw new MatrixInvertException();
        return inverse;
    }
    public static MatrixFloat InvertByRowReduction(MatrixFloat matrixFloat) {
        return matrixFloat.InvertByRowReduction();
    }
    
    public MatrixFloat SubMatrix(int m, int n) {
        MatrixFloat subMatrix = new MatrixFloat(NbLines-1, NbColumns - 1);

        int GetIndex(int a, int b) {
            if (a < b) return a;
            return a - 1;
        }

        for (int i = 0; i < NbLines; i++) {
            for (int j = 0; j < NbColumns; j++) {
                if(i == m || j == n) continue;
                subMatrix[GetIndex(i, m), GetIndex(j, n)] = this[i, j];
            }
        }

        return subMatrix;
    }
    
    public static MatrixFloat SubMatrix(MatrixFloat matrixFloat, int m, int n) {
        return matrixFloat.SubMatrix(m, n);
    }
    
    static float GetCofact(int k) {
        return k % 2 == 0 ? 1f : -1f;
    }
    
    public static float Determinant(MatrixFloat m) {
        float determinant = 0f;
        
        for (int i = 0; i < m.NbLines; i++) {
            determinant += GetCofact(i) * m[i,0] * Determinant(SubMatrix(m, i, 0));
        }

        if (m.NbLines == 2) {
            return m[0, 0] * m[1, 1] - m[1, 0] * m[0, 1];
        }

        if (m.NbLines == 1) {
            return m[0, 0];
        }

        return determinant;
    }
    
    public MatrixFloat Adjugate() { //Attention c'est pas une comatrice c'est la transposee de la comat
        MatrixFloat adjM = new MatrixFloat(this);
        
        for (int i = 0; i < NbLines; i++) {
            for (int j = 0; j < NbColumns; j++) {
                adjM[j, i] = GetCofact(i+j) * Determinant(SubMatrix(i, j));
            }
        }

        return adjM;
    }
    
    public static MatrixFloat Adjugate(MatrixFloat m) {
        return m.Adjugate();
    }
    
    public MatrixFloat InvertByDeterminant() {
        float det = MatrixFloat.Determinant(this);
        if (det == 0) throw new MatrixInvertException();
        return (1f / det) * this.Adjugate(); //.Transpose();
    }
    
    public static MatrixFloat InvertByDeterminant(MatrixFloat m) {
        return m.InvertByDeterminant();
    }
}