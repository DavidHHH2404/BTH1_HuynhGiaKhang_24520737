using System;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Threading.Tasks;
using System.Xml.Linq;

class Program
{
    static int NhapSo(int x)
    {   switch(x)
        {
            case 0:
                Console.Write("Nhap so dong: ");
                break;
            case 1:
                Console.Write("Nhap so cot: ");
                break;
        }
        string input = Console.ReadLine();
        if (!BigInteger.TryParse(input, out BigInteger a))
        {
            Console.WriteLine("Nhap khong hop le.");
            Environment.Exit(0);
        }
        if (a < 0)
        {
            Console.WriteLine("Nhap so nguyen duong.");
            Environment.Exit(0);
        }
        if (a == 0)
        {
            Console.WriteLine("Phai co it nhat 1 dong hoac 1 cot");
            Environment.Exit(0);
        }
        if (a > int.MaxValue || a < int.MinValue)
        {
            Console.WriteLine("So qua lon/nho (Vuot qua gioi han)");
            Environment.Exit(0);
        }
        return (int)a;
    }

    static void Main()
    {
        int n = NhapSo(0);
        int m = NhapSo(1);

        int[,] mt = TaoMaTran(new int[n, m], n, m);
        Console.WriteLine("Ma tran da tao:");

        XuatMaTran(mt, n, m);

        (int max, int min) = TimMaxMin(mt);

        Console.WriteLine($"\nMax: {max}, Min: {min}");

        Console.WriteLine($"\nChi so dong co tong lon nhat: {XuatMaxDong(mt, n, m)}");

        Console.WriteLine($"\nTong cac phan tu khong phai so nguyen to: {SumNotPrime(mt, n, m)}");

        Console.Write("\nNhap chi so dong can xoa: ");
        int k = int.Parse(Console.ReadLine());
        int[,] mt2 = XoaDong(mt, n, m, k);
        int n1 = mt2.GetLength(0);
        Console.WriteLine($"Ma tran sau khi xoa dong {k}:");
        XuatMaTran(mt2, n1, m);

        Console.WriteLine($"\nChi so cot chua phan tu lon nhat: {TimCotChuaMax(mt)}");
        int cIdx = TimCotChuaMax(mt);
        int[,] mt3 = XoaCotChuaMax(mt, cIdx);
        int m1 = mt3.GetLength(1);
        Console.WriteLine($"Ma tran sau khi xoa cot {cIdx}:");
        XuatMaTran(mt3, n, m1);
    }
    static int[,] TaoMaTran(int[,] mt, int n, int m)
    {
        Random rand = new Random();
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < m; j++)
            {
                mt[i, j] = rand.Next(-1000, 1000);
            }
        }
        return mt;
    }
    static void XuatMaTran(int[,] mt, int n, int m)
    {
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < m; j++)
            {
                Console.Write(mt[i, j] + "\t");
            }
            Console.WriteLine();
        }
    }
    static (int max, int min) TimMaxMin(int[,] mt)
    {
        int max = mt[0, 0], min = mt[0, 0];
        foreach (int val in mt)
        {
            if (val > max) max = val;
            if (val < min) min = val;
        }
        return (max, min);
    }
    static int XuatMaxDong(int[,] mt, int n, int m)
    {
        int max = int.MinValue, idx = -1;
        for (int i = 0; i < n; i++)
        {
            int sum = 0;
            for (int j = 0; j < m; j++)
            {
                sum += mt[i, j];
                if (sum > max)
                {
                    max = sum;
                    idx = i;
                }
            }
        }
        return idx;
    }
    static bool checkSNT(int n)
    {
        if (n <= 1) return false;
        if (n == 2) return true;
        if (n % 2 == 0) return false;

        int limit = (int)Math.Sqrt(n);
        for (int i = 3; i <= limit; i += 2)
            if (n % i == 0) return false;

        return true;
    }
    static int SumNotPrime(int[,] mt, int n, int m)
    {
        int sum = 0;
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < m; j++)
            {
                if (!checkSNT(mt[i, j]))
                {
                    sum += mt[i, j];
                }
            }
        }
        return sum;
    }
    static int[,] XoaDong(int[,] mt, int n, int m, int k)
    {
        if (k < 0 || k >= n)
        {
            return mt;
        }
        int[,] newMT = new int[n - 1, m];
        for (int i = 0, newI = 0; i < n; i++)
        {
            if (i == k) continue;
            for (int j = 0; j < m; j++)
            {
                newMT[newI, j] = mt[i, j];
            }
            newI++;
        }
        return newMT;
    }
    static int TimCotChuaMax(int[,] mt)
    {
        int n = mt.GetLength(0), m = mt.GetLength(1);
        int max = mt[0, 0], cIdx = 0;
        for (int i = 0; i < n; i++)
            for (int j = 0; j < m; j++)
                if (mt[i, j] > max)
                {
                    max = mt[i, j];
                    cIdx = j;
                }
        return cIdx;
    }
    static int[,] XoaCotChuaMax(int[,] mt, int cIdx)
    {
        int n = mt.GetLength(0), m = mt.GetLength(1);
        if (cIdx < 0 || cIdx >= m) return mt;
        int[,] newMT = new int[n, m - 1];
        for (int i = 0; i < n; i++)
        {
            for (int j = 0, nj = 0; j < m; j++)
            {
                if (j == cIdx) continue;
                newMT[i, nj++] = mt[i, j];
            }
        }
        return newMT;
    }
}