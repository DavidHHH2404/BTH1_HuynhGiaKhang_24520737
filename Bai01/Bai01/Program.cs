using System;
using System.Numerics;

public class Checker
{
    public bool CheckSNT(int n)
    {
        if (n <= 1) return false;
        if (n <= 3) return true;
        if (n % 2 == 0 || n % 3 == 0) return false;
        for (int i = 5; i <= Math.Sqrt(n); i+=6)
        {
            if (n % i == 0 || (n % (i+2)) == 0) return false;
        }
        return true;
    }
    public bool CheckSCP(int n)
    {
        int m = (int)Math.Sqrt(n);
        return m * m == n;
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
            return -1;
        }
        if (n < 0)
        {
            Console.WriteLine("So phan tu khong hop le.");
            return -1;
        }
        if (n == 0)
        {
            Console.WriteLine("Mang rong.");
            return -1;
        }
        if (n > int.MaxValue || n < int.MinValue)
        {
            Console.WriteLine("So qua lon/nho (Vuot qua gioi han).");
            return -1;
        }
        return (int)n;
    }
    static void Main()
    {
        int n = NhapSo();
        if (n == -1) return;
        int[] numbers = new int[n];
        Random rand = new Random();
        Checker checker = new Checker();
        int dem = 0;
        int MinSCP = int.MaxValue;
        for (int i = 0; i < n; i++)
        {
            numbers[i] = rand.Next(0, 2000);
            if (checker.CheckSNT(numbers[i]))
            {
                dem++;
            }
            if (checker.CheckSCP(numbers[i]))
            {
                MinSCP = Math.Min(MinSCP, numbers[i]);
            }

        }
        for (int i = 0; i < n; i++)
        {
            Console.Write(numbers[i] + " ");
        }
        int sum = 0;
        for (int i = 0; i < n; i++)
        {
            sum += numbers[i] % 2 != 0 ? numbers[i] : 0;
        }
        Console.WriteLine("\nTong cac so le: " + sum);
        Console.WriteLine("So luong so nguyen to: " + dem);
        Console.WriteLine("So chinh phuong nho nhat: " + (MinSCP == int.MaxValue ? -1 : MinSCP));
    }
}




