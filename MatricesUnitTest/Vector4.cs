using Maths_Matrices.Tests;

namespace MatricesUnitTest;

public class Vector4
{
    public float x;
    public float y;
    public float z;
    public float w;
    
    public Vector4(float x, float y, float z, float w) {
        this.x = x;
        this.y = y;
        this.z = z;
        this.w = w;
    }

    private MatrixFloat ToMatrixFloat() {
        return new MatrixFloat(new [,]{{x},{y},{z},{w}});
    }
    
    private static Vector4 MatrixToVector(MatrixFloat m) {
        if (m.NbLines != 4 || m.NbColumns != 1) return null;
        return new Vector4(m[0, 0], m[1, 0], m[2, 0], m[3, 0]);
    }

    public static Vector4 operator *(MatrixFloat left, Vector4 v) {
        return MatrixToVector(left * v.ToMatrixFloat());
    }

    public static implicit operator Vector3(Vector4 vec) {
        return new Vector3(vec.x, vec.y, vec.z);
    }
}