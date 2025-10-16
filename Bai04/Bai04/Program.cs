using System;
using System.Numerics;

class Program
{
    static bool checkNamNhuan(int year)
    {
        if ((year % 4 == 0 && year % 100 != 0) || (year % 400 == 0))
            return true;
        return false;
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
        int month, year; 
        month = NhapSo("thang");
        year = NhapSo("nam");
        switch (month)
        {
            case 1:
            case 3:
            case 5:
            case 7:
            case 8:
            case 10:
            case 12:
                Console.WriteLine("So ngay trong thang la: 31");
                break;
            case 4:
            case 6:
            case 9:
            case 11:
                Console.WriteLine("So ngay trong thang la: 30");
                break;
            case 2:
                if (checkNamNhuan(year))
                    Console.WriteLine("So ngay trong thang la: 29");
                else
                    Console.WriteLine("So ngay trong thang la: 28");
                break;
            default:
                Console.WriteLine("Khong hop le");
                break;
        }

    }
}