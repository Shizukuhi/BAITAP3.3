using System;
using System.Collections.Generic;
class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        int n;
        while (true)
        {
            Console.Write("Nhập số nguyên dương N: ");
            if (int.TryParse(Console.ReadLine(), out n) && n > 0)
            {
                break;
            }
            Console.WriteLine("Lỗi: Vui lòng nhập vào một số nguyên lớn hơn 0!");
        }
        string perfectStr = IsPerfectNumber(n) ? $"{n} là Số hoàn hảo!" : $"{n} KHÔNG là Số hoàn hảo!";
        string primeStr = IsPrime(n) ? $"{n} là Số nguyên tố." : $"{n} KHÔNG là Số nguyên tố.";
        string fiboStr = GetFibonacci(n);

        Console.WriteLine($"Output: {perfectStr} {primeStr} Dãy Fibonacci {n} số: `{fiboStr}`.");
    }
    static bool IsPrime(int n)
    {
        if (n < 2) return false;
        int i = 2;
        while (i <= Math.Sqrt(n))
        {
            if (n % i == 0) return false;
            i++;
        }
        return true;
    }
    static bool IsPerfectNumber(int n)
    {
        if (n <= 1) return false;
        int sum = 0;
        for (int i = 1; i <= n / 2; i++)
        {
            if (n % i == 0) sum += i;
        }
        return sum == n;
    }
    static string GetFibonacci(int n)
    {
        List<long> fiboList = new List<long>();
        long a = 0, b = 1;

        for (int i = 0; i < n; i++)
        {
            fiboList.Add(a);
            long next = a + b;
            a = b;
            b = next;
        }

        return string.Join(", ", fiboList);
    }
}