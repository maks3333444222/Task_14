using System;

public struct Vector3D
{
    public double X;
    public double Y;
    public double Z;

    public Vector3D(double x, double y, double z)
    {
        X = x;
        Y = y;
        Z = z;
    }

    public double Length => Math.Sqrt(X * X + Y * Y + Z * Z);

    public void Add(Vector3D other)
    {
        X += other.X;
        Y += other.Y;
        Z += other.Z;
    }

    public void Scale(double factor)
    {
        X *= factor;
        Y *= factor;
        Z *= factor;
    }

    public override string ToString() => $"[X: {X:F1}, Y: {Y:F1}, Z: {Z:F1}]";
}
