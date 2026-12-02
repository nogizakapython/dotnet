using System;
using System.Linq;
// using System.Buffers;

class Program
{
    static void Main()
    {
        // 自分の得意な言語で
        // Let's チャレンジ！！
        var line = Console.ReadLine();
        var array1 = line.Split(' ');
        int n = Int32.Parse(array1[0]);
        int m = Int32.Parse(array1[1]);
        int l = Int32.Parse(array1[2]);
        string[] array2 = Console.ReadLine().Split(' ').ToArray();
        string s = array2[n-1];
        char s1 = s[l-1];
        Console.WriteLine(s1);
    }
}