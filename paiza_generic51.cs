using System;
using System.Linq;

class Program
{
    static void Main()
    {
        // 自分の得意な言語で
        // Let's チャレンジ！！
        var data = Console.ReadLine();
        var array1 = data.Split(' ');
        int n = Int32.Parse(array1[0]);
        int m = Int32.Parse(array1[1]);
        string[] array2 = Console.ReadLine().Split(' ').ToArray();
        Console.WriteLine(array2[n-1]);
    }
}