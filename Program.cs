using System.Collections;
using System.ComponentModel;

namespace OOP_Assignment_6
{
    #region Project1
    public class Point3D : ICloneable 
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Z { get; set; }

        public Point3D()
        {
            X = 0;
            Y = 0;
            Z = 0;
        }
        public Point3D(int x) : this()
        {
            X = x;
        }
        public Point3D(int x, int y) : this(x)
        {
            Y = y;
        }
        public Point3D(int x, int y, int z) : this(x, y)
        {
            Z = z;
        }

        public override string ToString()
        {
            return $"Point Coordinates: ({X}, {Y}, {Z})";
        }

        public static Point3D CreatPoint()
        {
            bool flag = false;
            int x , y, z;
            do
            {
                Console.Write("Enter X coordinate: ");
                flag = int.TryParse(Console.ReadLine(), out x);
            }
            while (!flag);

            do
            {
                Console.Write("Enter Y coordinate: ");
                flag = int.TryParse(Console.ReadLine(), out y);
            }
            while (!flag);
            do
            {
                Console.Write("Enter Z coordinate: ");
                flag = int.TryParse(Console.ReadLine(), out z);
            }while (!flag);
            return new Point3D(x, y, z);
        }

        public static bool operator ==(Point3D p1, Point3D p2)
        {
            return p1.X == p2.X && p1.Y == p2.Y && p1.Z == p2.Z;
        }
        public static bool operator !=(Point3D p1, Point3D p2)
        {
            return p1.X != p2.X || p1.Y != p2.Y || p1.Z != p2.Z;
        }

        public object Clone()
        {
            return new Point3D(X, Y, Z);
        }


    }

    public class Point3DComparer : IComparer<Point3D>
    {
        public int Compare(Point3D? p1, Point3D? p2) 
        {
            if (p1 is null && p2 is null) return 0;
            if (p1 is null) return -1;
            if (p2 is null) return 1;

            if(p1.X != p2.X)
                return p1.X.CompareTo(p2.X);
            return p1.Y.CompareTo(p2.Y);
        }
    }
    #endregion
    #region Project2
    public static class Maths
    {
        public static int Add(int a, int b)
        {
            return a + b;
        }   
        public static int Subtract(int a, int b)
        {
            return a - b;
        }
        public static int Multiply(int a, int b)
        {
            return a * b;
        }
        public static double Divide(double a, double b)
        {
            if (b == 0)
            {
                Console.WriteLine("you can not divide by zero");
            }
            return a / b;
        }
    }
    #endregion
    #region Project3
    public abstract class Discount
    {
        public string? Name { get; set; }
        public abstract decimal CalculateDiscount(decimal price, int quantity);
    }

    public class PercentageDiscount : Discount
    {
        int Percantage;
        public PercentageDiscount(int percentage)
        {
            Percantage = percentage;
        }
        public override decimal CalculateDiscount(decimal price, int quantity)
        {
            return (price * quantity) * (Percantage / 100);
        }
    }

    public class FlatDiscount : Discount
    {
        int Amount;
        public FlatDiscount(int amount)
        {
            Amount = amount;
        }
        public override decimal CalculateDiscount(decimal price, int quantity)
        {
            return Amount * Math.Min(quantity, 1);
        }
    }
    public class BuyOneGetOneDiscount : Discount
    {
        public BuyOneGetOneDiscount()
        {
        }
        public override decimal CalculateDiscount(decimal price, int quantity)
        {
            if (quantity > 1)
            {
                return (price / 2) * (quantity / 2);
            }
             return 0;
        }
    }

    public abstract class User
    {
        public string Username { get; set; }

        public abstract Discount GetDiscount();
    }
    public class RegularUser : User
    {
        public override Discount GetDiscount()
        {
            Console.WriteLine("choose discount czdfsdtype");
            return new PercentageDiscount(5);
        }
    }
    public class PremiumUser : User
    {
        public override Discount GetDiscount()
        {
            return new FlatDiscount(100);
        }
    }
    public class GuestUser : User
    {
        public override Discount GetDiscount()
        {
            return null;
        }
    }
    #endregion
    internal class Program
    {
        static void Main()
        {
            //#region Project1_test
            //Point3D point1 = new Point3D(1, 2, 3);
            //Point3D point2 = new Point3D(1, 2, 3);
            //if (point1 == point2)
            //{
            //    Console.WriteLine("points are equal");
            //}
            //else
            //{
            //    Console.WriteLine("points are not equal");
            //}
            //#endregion
            //#region Project2_test
            //Console.WriteLine("Addition: " + Maths.Add(5, 3));
            //Console.WriteLine("Subtraction: " + Maths.Subtract(5, 3));
            //Console.WriteLine("Multiplication: " + Maths.Multiply(5, 3));
            //Console.WriteLine("Division: " + Maths.Divide(5, 3));
            //#endregion
            #region Project3_test
            Console.WriteLine("choose User type");
            Console.WriteLine("1 => Regular User");
            Console.WriteLine("2 => Premiume User");
            Console.WriteLine("3 => Guest User");
            int userTypeNumber = -1;
            bool flag = false;
            do
            {
                Console.Write("Enter user type number (1, 2, 3): ");
                flag = int.TryParse(Console.ReadLine(), out userTypeNumber);
            } while (!flag || (userTypeNumber != 1 && userTypeNumber != 2 && userTypeNumber != 3));



            User user = userTypeNumber switch
            {
                1 => new RegularUser { Username = "RegularUser"},
                2 => new PremiumUser { Username = "PremiumUser" },
                3 => new GuestUser { Username = "GuestUser" },
            };
            Console.WriteLine("you have chosen user type: " + user.Username);
            Console.WriteLine("===================");
            Console.Write("enter price: ");
            flag = false;
            decimal price = 0;
            do
            {
                flag = decimal.TryParse(Console.ReadLine(), out price);
                if (!flag || price < 0)
                {
                    Console.WriteLine("Invalid input. Please enter a valid price.");
                }
            } while (!flag || price < 0);
            flag = false;
            int quantity = 0;
            Console.Write("enter quantity: ");
            do
            {
                flag = int.TryParse(Console.ReadLine(), out quantity);
                if (!flag || quantity < 0)
                {
                    Console.WriteLine("Invalid input. Please enter a valid quantity.");
                }
            } while (!flag || quantity < 0);

            Discount? discount = user.GetDiscount();
            if (discount is not null)
            {
                decimal discountAmount = discount.CalculateDiscount(price, quantity);
                Console.WriteLine($"Discount for {user.Username}: {discountAmount:C}");
                Console.WriteLine($"Total price after discount: {(price * quantity - discountAmount):C}");
            }
            else
            {
                Console.WriteLine("No discount available for Guest User.");
            }
            #endregion
        }
    }
}