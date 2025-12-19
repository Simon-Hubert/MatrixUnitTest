using Maths_Matrices.Tests;

namespace MatricesUnitTest;

public class MatrixRowReductionAlgorithm
{
    public static (MatrixFloat, MatrixFloat) Apply(MatrixFloat m1, MatrixFloat m2) {
        MatrixFloat aMatrix = MatrixFloat.GenerateAugmentedMatrix(m1, m2);
        for (int i = 0, j = 0; i < aMatrix.NbLines && j < m1.NbColumns ;) {
            float max = aMatrix[i,j];
            int k = i;
            
            for (int l = i; l < aMatrix.NbLines; l++) {
                if ((aMatrix[l, j] <= max) || aMatrix[l, j] == 0 ) continue;
                max = aMatrix[l, j];
                k = l;
            }

            if ( max > -0.001f && max < 0.001f) {
                j++;
                continue;
            }
            
            if(k!=i) MatrixElementaryOperations.SwapLines(aMatrix, i, k);
            MatrixElementaryOperations.MultiplyLine(aMatrix, i, 1f/aMatrix[i,j]);
            for (int r = 0; r < aMatrix.NbLines; r++) {
                if(r == i) continue;
                MatrixElementaryOperations.AddLineToAnother(aMatrix, i, r, -aMatrix[r,j]);
            }
            j++;
            i++;
        }

        return aMatrix.Split(m1.NbColumns-1);
    }
}