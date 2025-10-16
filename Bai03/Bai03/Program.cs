using System;
using System.Numerics; 
class Program
{
    struct Date
    {
        public int day;
        public int month;
        public int year;
    }

    static bool checkDate(Date n)
    {
        if (n.year <= 0 || n.month < 1 || n.month > 12 || n.day < 1 || n.day > 31)
            return false;

        if (n.month == 2)
        {
            bool namNhuan = (n.year % 4 == 0 && n.year % 100 != 0) || (n.year % 400 == 0);
            return n.day <= (namNhuan ? 29 : 28);
        }
        else if (n.month == 4 || n.month == 6 || n.month == 9 || n.month == 11)
        {
            return n.day <= 30;
        }
        else
        {
            return n.day <= 31;
        }
    }

    static int NhapSo(string s)
    {
        Console.Write($"Nhap {s}: ");
        string input = Console.ReadLine();

        if (!BigInteger.TryParse(input, out BigInteger a))
        {
            Console.WriteLine($"{s} khong hop le");
            Environment.Exit(0);
        }

        if (a > int.MaxValue || a < int.MinValue)
        {
            Console.WriteLine($"So qua lon/nho (Vuot gioi han).");
            Environment.Exit(0);
        }

        return (int)a;
    }

    static void Main()
    {
        Date n;
        n.day = NhapSo("ngay");
        n.month = NhapSo("thang");
        n.year = NhapSo("nam");

        if (checkDate(n))
        {
            Console.WriteLine("Ngay thang nam hop le");
        }
        else
        {
            Console.WriteLine("Ngay thang nam khong hop le");
        }
    }
}
