using Maths_Matrices.Tests;

namespace MatricesUnitTest;

public class Transform
{
    private Vector3 _localPosition;
    private Vector3 _localRotation;
    private Vector3 _localScale;

    private MatrixFloat _localTranslationMatrix;
    private MatrixFloat _localRotationMatrix;
    private MatrixFloat _localRotationXMatrix;
    private MatrixFloat _localRotationYMatrix;
    private MatrixFloat _localRotationZMatrix;
    private MatrixFloat _localScaleMatrix;
    private MatrixFloat _localToWorldMatrix;

    private Transform? _parent;
    private List<Transform> _children = new List<Transform>();

    public Vector3 LocalPosition
    {
        get => _localPosition;
        set => UpdateLocalPosition(value);
    }

    public Vector3 LocalRotation
    {
        get => _localRotation;
        set => UpdateLocalRotation(value);
    }

    public Vector3 LocalScale
    {
        get => _localScale;
        set => UpdateLocalScale(value);
    }

    private void UpdateLocalPosition(Vector3 value) {
        _localPosition = value;
        _localTranslationMatrix[0, 3] = value.x;
        _localTranslationMatrix[1, 3] = value.y;
        _localTranslationMatrix[2, 3] = value.z;
        UpdateLocalToWorldMatrix();
    }

    private void UpdateLocalRotation(Vector3 value) {
        _localRotation = value;
        float degToRad = 2f * MathF.PI / 360f;
        float sinX = MathF.Sin(value.x * degToRad);
        float cosX = MathF.Cos(value.x * degToRad);
        float sinY = MathF.Sin(value.y * degToRad);
        float cosY = MathF.Cos(value.y * degToRad);
        float sinZ = MathF.Sin(value.z * degToRad);
        float cosZ = MathF.Cos(value.z * degToRad);

        _localRotationMatrix[0, 0] = cosY * cosZ + sinX * sinY * sinZ;
        _localRotationMatrix[0, 1] = -cosY * sinZ + sinX * sinY * cosZ;
        _localRotationMatrix[0, 2] = cosX * sinY;
        _localRotationMatrix[1, 0] = cosX * sinZ;
        _localRotationMatrix[1, 1] = cosX * cosZ;
        _localRotationMatrix[1, 2] = -sinX;
        _localRotationMatrix[2, 0] = -sinY * cosZ + cosY * sinX * sinZ;
        _localRotationMatrix[2, 1] = sinY * sinZ + cosY * sinX * cosZ;
        _localRotationMatrix[2, 2] = cosX * cosY;

        _localRotationXMatrix[1, 1] = cosX;
        _localRotationXMatrix[1, 2] = -sinX;
        _localRotationXMatrix[2, 1] = sinX;
        _localRotationXMatrix[2, 2] = cosX;

        _localRotationYMatrix[0, 0] = cosY;
        _localRotationYMatrix[0, 2] = sinY;
        _localRotationYMatrix[2, 0] = -sinY;
        _localRotationYMatrix[2, 2] = cosY;

        _localRotationZMatrix[0, 0] = cosZ;
        _localRotationZMatrix[0, 1] = -sinZ;
        _localRotationZMatrix[1, 0] = sinZ;
        _localRotationZMatrix[1, 1] = cosZ;
        UpdateLocalToWorldMatrix();
    }


    private void UpdateLocalScale(Vector3 value) {
        _localScale = value;
        _localScaleMatrix[0, 0] = value.x;
        _localScaleMatrix[1, 1] = value.y;
        _localScaleMatrix[2, 2] = value.z;
        UpdateLocalToWorldMatrix();
    }

    private void UpdateLocalToWorldMatrix() {
        _localToWorldMatrix = (_localTranslationMatrix * (_localRotationMatrix * _localScaleMatrix));
        if (_parent != null) {
            _localToWorldMatrix = _parent._localToWorldMatrix * _localToWorldMatrix;
        }

        foreach (Transform child in _children) {
            child.UpdateLocalToWorldMatrix();
        }
    }

    public MatrixFloat LocalTranslationMatrix => _localTranslationMatrix;
    public MatrixFloat LocalRotationMatrix => _localRotationMatrix;
    public MatrixFloat LocalRotationXMatrix => _localRotationXMatrix;
    public MatrixFloat LocalRotationYMatrix => _localRotationYMatrix;
    public MatrixFloat LocalRotationZMatrix => _localRotationZMatrix;
    public MatrixFloat LocalScaleMatrix => _localScaleMatrix;
    public MatrixFloat LocalToWorldMatrix => _localToWorldMatrix;
    public MatrixFloat WorldToLocalMatrix => _localToWorldMatrix.InvertByDeterminant();

    public Vector3 WorldPosition
    {
        get => _localToWorldMatrix * new Vector4(0, 0, 0, 1);
        set => UpdateLocalPosition(_localToWorldMatrix.InvertByDeterminant() * value);
    }

    public Quaternion LocalRotationQuaternion
    {
        get => Quaternion.Euler(_localRotation.x, _localRotation.y, _localRotation.z);
        set => UpdateLocalRotation(value.EulerAngles);
    }

    public Transform() {
        _localRotation = new Vector3(0, 0, 0);
        _localPosition = new Vector3(0, 0, 0);
        _localScale = new Vector3(1, 1, 1);
        _localTranslationMatrix = MatrixFloat.Identity(4);
        _localRotationMatrix = MatrixFloat.Identity(4);
        _localRotationXMatrix = MatrixFloat.Identity(4);
        _localRotationYMatrix = MatrixFloat.Identity(4);
        _localRotationZMatrix = MatrixFloat.Identity(4);
        _localScaleMatrix = MatrixFloat.Identity(4);
        _localToWorldMatrix = MatrixFloat.Identity(4);
    }

    public void SetParent(Transform tParent) {
        _parent = tParent;
        tParent._children.Add(this);
        UpdateLocalToWorldMatrix();
    }
}