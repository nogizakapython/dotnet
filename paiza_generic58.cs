using System;
using System.Linq;
using System.Collections.Generic;


class Program
{
    static void Main()
    {
        // 自分の得意な言語で
        // Let's チャレンジ！！
        int n = Int32.Parse(Console.ReadLine());
        int[] array1 = Console.ReadLine().Split(' ').Select(int.Parse).ToArray();
        List<int> array2 = array1.ToList();
        array2.Sort();
        
        Console.WriteLine(array2[n-1].ToString() + " " + array2[0].ToString());
    }
}