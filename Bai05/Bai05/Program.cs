using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        Console.Write("Nhap ngay (dd/MM/yyyy): ");
        string? input = Console.ReadLine();

        if (DateTime.TryParseExact(input, "dd/MM/yyyy", null, DateTimeStyles.None, out DateTime date))
        {
            string[] thu = { "Chu nhat", "Thu hai", "Thu ba", "Thu tu", "Thu nam", "Thu sau", "Thu bay" };
            int dayOfWeek = (int)date.DayOfWeek;
            Console.WriteLine($"Ngày {date:dd/MM/yyyy} là {thu[dayOfWeek]}.");
        }
        else
        {
            Console.WriteLine("Ngay khong hop le (Nhap theo dinh dang dd/MM/yyyy VD: 01/01/2000).");
        }
    }
}
