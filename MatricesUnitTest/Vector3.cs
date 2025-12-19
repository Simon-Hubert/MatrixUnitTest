using System.Runtime.CompilerServices;
using Maths_Matrices.Tests;

namespace MatricesUnitTest;

public class Vector3
{
    public float x;
    public float y;
    public float z;
    
    public Vector3(float x, float y, float z) {
        this.x = x;
        this.y = y;
        this.z = z;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public float sqrMagnitude() {
        return x * x + y * y + z * z;
    }
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public float Magnitude() {
        return MathF.Sqrt(sqrMagnitude());
    }

    public Vector3 Normalized() {
        return this / Magnitude();
    }

    private MatrixFloat ToMatrixFloat() {
        return new MatrixFloat(new [,]{{x},{y},{z},{1}});
    }
    
    private static Vector4 MatrixToVector(MatrixFloat m) {
        if (m.NbLines != 4 || m.NbColumns != 1) return null;
        return new Vector4(m[0, 0], m[1, 0], m[2, 0], m[3, 0]);
    }

    public static Vector4 operator *(MatrixFloat left, Vector3 v) {
        return MatrixToVector(left * v.ToMatrixFloat());
    }

    public static Vector3 operator /(Vector3 v, float k) {
        return new Vector3(v.x / k, v.y / k, v.z / k);
    }
}