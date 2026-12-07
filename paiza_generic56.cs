using System;
using System.Linq;
using System.Collections.Generic;


class Program
{
    static void Main()
    {
        // 自分の得意な言語で
        // Let's チャレンジ！！
        var line = Console.ReadLine();
        var array1 = line.Split(' ');
        int n = Int32.Parse(array1[0]);
        int k = Int32.Parse(array1[1]);
        string[] array2 = Console.ReadLine().Split(' ').ToArray();
        List<string> array3 = array2.ToList();
        array3.Sort();
        Console.WriteLine(array3[k-1]);
    }
}