using System;
using System.Numerics;
public class Checker
{
    public bool CheckSNT(int n)
    {
        if (n <= 1) return false;
        if (n <= 3) return true;
        if (n % 2 == 0 || n % 3 == 0) return false;

        for (int i = 5;  i <= Math.Sqrt(n); i += 6)
        {
            if (n % i == 0 || n % (i + 2) == 0)
                return false;
        }
        return true;
    }
}

class Program
{
    static int NhapSo()
    {
        Console.Write("Nhap n: ");
        string input = Console.ReadLine();
        if (!BigInteger.TryParse(input, out BigInteger n))
        {
            Console.WriteLine("Nhap khong hop le.");
            Environment.Exit(0);
        }
        if (n > int.MaxValue || n < int.MinValue)
        {
            Console.WriteLine("So qua lon/nho (Vuot qua gioi han)");
            Environment.Exit(0);
        }
        return (int)n;
    }
    static void Main()
    {
        Checker checker = new Checker();
        int n = NhapSo();
        if (n <= 2)
        {
            Console.WriteLine($"Khong ton tai so nguyen to be hon {n}.");
            return;
        }

        int sum = 0;
        for (int i = 2; i < n; i++)
        {
            if (checker.CheckSNT(i))
                sum += i;
        }

        Console.WriteLine($"Tong cac so nguyen to nho hon {n} la: " + sum);
    }
}
