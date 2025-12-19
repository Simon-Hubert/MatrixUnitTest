using Maths_Matrices.Tests;

namespace MatricesUnitTest;

public class MatrixElementaryOperations
{
    public static void SwapLines(MatrixInt m, int l1, int l2) {
        for (int j = 0; j < m.NbColumns; j++) {
            (m[l1, j], m[l2, j]) = (m[l2, j], m[l1, j]);
        }
    }
    
    public static void SwapColumns(MatrixInt m, int c1, int c2) {
        for (int i = 0; i < m.NbLines; i++) {
            (m[i, c1], m[i, c2]) = (m[i, c2], m[i, c1]);
        }
    }
    
    public static void MultiplyLine(MatrixInt m, int line, int k) {
        if (k == 0) {
            throw new MatrixScalarZeroException();
        }
        for (int j = 0; j < m.NbColumns; j++) {
            m[line, j] *= k;
        }
    }
    public static void MultiplyColumn(MatrixInt m, int col, int k) {
        if (k == 0) {
            throw new MatrixScalarZeroException();
        }
        for (int i = 0; i < m.NbLines; i++) {
            m[i, col] *= k;
        }
    }
    public static void AddLineToAnother(MatrixInt m, int l1, int l2, int k) {
        if (k == 0) {
            throw new MatrixScalarZeroException();
        }
        for (int j = 0; j < m.NbColumns; j++) {
            m[l2, j] += m[l1, j] * k;
        }
    }
    
    public static void AddColumnToAnother(MatrixInt m, int c1, int c2, int k) {
        if (k == 0) {
            throw new MatrixScalarZeroException();
        }
        for (int i = 0; i < m.NbLines; i++) {
            m[i, c2] += m[i, c1] * k;
        }
    }
    
    public static void SwapLines(MatrixFloat m, int l1, int l2) {
        for (int j = 0; j < m.NbColumns; j++) {
            (m[l1, j], m[l2, j]) = (m[l2, j], m[l1, j]);
        }
    }
    
    public static void SwapColumns(MatrixFloat m, int c1, int c2) {
        for (int i = 0; i < m.NbLines; i++) {
            (m[i, c1], m[i, c2]) = (m[i, c2], m[i, c1]);
        }
    }
    
    public static void MultiplyLine(MatrixFloat m, int line, float k) {
        if (k == 0) {
            throw new MatrixScalarZeroException();
        }
        for (int j = 0; j < m.NbColumns; j++) {
            m[line, j] *= k;
        }
    }
    public static void MultiplyColumn(MatrixFloat m, int col, float k) {
        if (k == 0) {
            throw new MatrixScalarZeroException();
        }
        for (int i = 0; i < m.NbLines; i++) {
            m[i, col] *= k;
        }
    }
    public static void AddLineToAnother(MatrixFloat m, int l1, int l2, float k) {
        for (int j = 0; j < m.NbColumns; j++) {
            m[l2, j] += m[l1, j] * k;
        }
    }
    
    public static void AddColumnToAnother(MatrixFloat m, int c1, int c2, float k) {
        if (k == 0) {
            throw new MatrixScalarZeroException();
        }
        for (int i = 0; i < m.NbLines; i++) {
            m[i, c2] += m[i, c1] * k;
        }
    }
}