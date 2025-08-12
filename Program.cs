namespace C__OOP6_ASS
{
    internal class Program
    {
        #region project1
        class Point3D : IComparable, ICloneable
        {
            public double X { get; set; }
            public double Y { get; set; }
            public double Z { get; set; }

            public Point3D() : this(0, 0, 0) { }
            public Point3D(double x, double y) : this(x, y, 0) { }
            public Point3D(double x, double y, double z)
            {
                X = x; Y = y; Z = z;
            }

            public override string ToString()
            {
                return $"Point Coordinates: ({X}, {Y}, {Z})";
            }

            public override bool Equals(object obj)
            {
                if (obj is Point3D other)
                    return X == other.X && Y == other.Y && Z == other.Z;
                return false;
            }

            public override int GetHashCode()
            {
                return X.GetHashCode() ^ Y.GetHashCode() ^ Z.GetHashCode();
            }

            public static bool operator ==(Point3D p1, Point3D p2)
            {
                if (ReferenceEquals(p1, p2)) return true;
                if ((object)p1 == null || (object)p2 == null) return false;
                return p1.Equals(p2);
            }

            public static bool operator !=(Point3D p1, Point3D p2)
            {
                return !(p1 == p2);
            }

            public int CompareTo(object obj)
            {
                if (obj is Point3D other)
                {
                    int result = X.CompareTo(other.X);
                    if (result == 0) result = Y.CompareTo(other.Y);
                    return result;
                }
                throw new ArgumentException("Object is not a Point3D");
            }

            public object Clone()
            {
                return new Point3D(X, Y, Z);
            }
        }

        #endregion
        #region Project2
        class Maths
        {
            public static double Add(double a, double b)
            {
                return a + b;
            }

            public static double Subtract(double a, double b)
            {
                return a - b;
            }

            public static double Multiply(double a, double b)
            {
                return a * b;
            }

            public static double Divide(double a, double b)
            {
                if (b == 0)
                {
                    Console.WriteLine("Error: Division by zero!");
                    return double.NaN;
                }
                return a / b;
            }
        }

        #endregion
        static void Main(string[] args)
        {
        #region Project1
        //    {
        //        double x1 = ReadDouble("Enter X1: ");
        //        double y1 = ReadDouble("Enter Y1: ");
        //        double z1 = ReadDouble("Enter Z1: ");

        //        double x2 = ReadDouble("Enter X2: ");
        //        double y2 = ReadDouble("Enter Y2: ");
        //        double z2 = ReadDouble("Enter Z2: ");

        //        Point3D P1 = new Point3D(x1, y1, z1);
        //        Point3D P2 = new Point3D(x2, y2, z2);

        //        Console.WriteLine(P1);
        //        Console.WriteLine(P2);

        //        Console.WriteLine(P1 == P2 ? "P1 and P2 are equal" : "P1 and P2 are NOT equal");

        //        Point3D[] points = {
        //    new Point3D(5, 2, 1),
        //    new Point3D(1, 5, 2),
        //    new Point3D(5, 1, 3),
        //    new Point3D(2, 2, 2)
        //};

        //        Array.Sort(points);

        //        Console.WriteLine("Sorted Points:");
        //        foreach (var p in points)
        //            Console.WriteLine(p);

        //        Point3D P3 = (Point3D)P1.Clone();
        //        Console.WriteLine($"Cloned Point: {P3}");
        //    }

        //    static double ReadDouble(string message)
        //    {
        //        double value;
        //        Console.Write(message);
        //        while (!double.TryParse(Console.ReadLine(), out value))
        //        {
        //            Console.WriteLine("Invalid number, try again:");
        //            Console.Write(message);
        //        }
        //        return value;
        //    }
            #endregion
        #region project2
            {
                Console.WriteLine("Add: " + Maths.Add(10, 5));
                Console.WriteLine("Subtract: " + Maths.Subtract(10, 5));
                Console.WriteLine("Multiply: " + Maths.Multiply(10, 5));
                Console.WriteLine("Divide: " + Maths.Divide(10, 5));
            }
            #endregion
        }
    }
}
