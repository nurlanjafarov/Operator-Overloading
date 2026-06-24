using System;
namespace Operator_Overloading
{
    class Vector
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }
        public Vector(double x, double y, double z)
        {
            X = x;
            Y = y;
            Z = z;
        }
        public static Vector operator *(Vector v, double s)
        {
            return new Vector(v.X * s, v.Y * s, v.Z * s);
        }
        public static Vector operator /(Vector v, double s)
        {
            if (s == 0) throw new Exception("Zero division error!");
            return new Vector(v.X / s, v.Y / s, v.Z / s);
        }
        public static Vector operator +(Vector v1, Vector v2)
        {
            return new Vector(v1.X + v2.X, v1.Y + v2.Y, v1.Z + v2.Z);
        }
        public static Vector operator -(Vector v1, Vector v2)
        {
            return new Vector(v1.X - v2.X, v1.Y - v2.Y, v1.Z - v2.Z);
        }
        private double lenght()
        {
            return (X * X) + (Y * Y) + (Z * Z);
        }
        public static bool operator >(Vector v1, Vector v2)
        {
            return v1.lenght() > v2.lenght();
        }
        public static bool operator <(Vector v1, Vector v2)
        {
            return v1.lenght() < v2.lenght();
        }
        public static bool operator ==(Vector v1, Vector v2)
        {
            return v1.X == v2.X && v1.Y == v2.Y && v1.Z == v2.Z;
        }
        public static bool operator !=(Vector v1, Vector v2)
        {
            return !(v1 == v2);
        }
        public override string ToString()
        {
            return "X: " + X + ", Y: " + Y + ", Z: " + Z;
        }
        public override bool Equals(object obj)
        {
            return base.Equals(obj);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Vector v1 = new Vector(12, 6, 4);
            Vector v2 = new Vector(6, 7, 7);
            Console.WriteLine("Vector 1:" + v1.ToString());
            Console.WriteLine("Vector 2:" + v2.ToString());
            Vector cem = v1 + v2;
            Console.WriteLine("+" + cem.ToString());
            Vector ferq = v1 - v2;
            Console.WriteLine("- " + ferq.ToString());
            Console.WriteLine(">< " + (v1 > v2));
        }
    }
}