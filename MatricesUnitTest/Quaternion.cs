using Maths_Matrices.Tests;

namespace MatricesUnitTest;

public struct Quaternion
{
    public float x;
    public float y;
    public float z;
    public float w;
    
    public Quaternion(float x, float y, float z, float w) {
        this.x = x;
        this.y = y;
        this.z = z;
        this.w = w;
    }
    
    public static Quaternion Identity => new Quaternion(0, 0, 0, 1);
    public MatrixFloat Matrix => new MatrixFloat(new[,] {
        { 1f - 2f*y*y - 2f*z*z, 2f*x*y - 2f*w*z, 2f*x*z + 2f*w*y, 0f },
        { 2f*x*y + 2f*w*z, 1f - 2f*x*x - 2f*z*z, 2f*y*z - 2f*w*x, 0f },
        { 2f*x*z - 2f*w*y, 2f*y*z + 2f*w*x, 1f - 2f*x*x - 2f*y*y, 0f },
        { 0f, 0f, 0f, 1f }
    });

    public Vector3 EulerAngles { get
    {
        MatrixFloat mat = Matrix;
        
        float x = MathF.Asin(-mat[1,2]);
        float y;
        float z;

        if (MathF.Cos(x) != 0) {
            y = MathF.Atan2(mat[0, 2], mat[2, 2]);
            z = MathF.Atan2(mat[1, 0], mat[1, 1]);
        }
        else {
            y = MathF.Atan2(-mat[2, 0], mat[0,0]);
            z = 0;
        }

        float rad2Deg = 1f / (2f * MathF.PI) * 360f;
        
        return new Vector3(x * rad2Deg,  y * rad2Deg,  z * rad2Deg);
    } }

    public static Quaternion AngleAxis(float angle, Vector3 axis) {
        axis = axis.Normalized();
        float halfAngle = angle/360*(2*MathF.PI) / 2;
        float sin = MathF.Sin(halfAngle);
        return new Quaternion(axis.x * sin, axis.y * sin, axis.z * sin, MathF.Cos(halfAngle));
    }
    
    private Quaternion Conjugate() {
        return new Quaternion(-x, -y, -z, w);
    }

    private float Magnitude() {
        return MathF.Sqrt(w * w + x * x + y * y + z * z);
    }

    private Quaternion Inverse() {
        float mag = Magnitude();
        return Conjugate() / (mag*mag);
    }

    public static Quaternion operator *(Quaternion left, Quaternion right) {
        return new Quaternion(
            left.w*right.x + left.x*right.w + left.y*right.z - left.z*right.y,
            left.w*right.y - left.x*right.z + left.y*right.w + left.z*right.x,
            left.w*right.z + left.x*right.y - left.y*right.x + left.z*right.w,
            left.w*right.w - left.x*right.x - left.y*right.y - left.z*right.z
            );
    }
    
    public static Quaternion operator /(Quaternion left, float k) {
        return new Quaternion(left.x/k, left.y/k, left.z/k, left.w/k);
    }

    public static Vector3 operator *(Quaternion q, Vector3 v) {
        Quaternion P = new Quaternion(v.x, v.y, v.z, 0);
        P = q * P * q.Inverse(); //A priori on utiliserait des Quaternions normalisés donc on pourrait prendre le conjugué
        return new Vector3(P.x, P.y, P.z);
    }
    
    public static Quaternion Euler(float x, float y, float z) {
        Quaternion qRX = AngleAxis(x, new Vector3(1,0,0));
        Quaternion qRY = AngleAxis(y, new Vector3(0,1,0));
        Quaternion qRZ = AngleAxis(z, new Vector3(0,0,1));
        return (qRY * qRX * qRZ).Normalized();
    }
    
    private Quaternion Normalized() {
        return this / Magnitude();
    }
}