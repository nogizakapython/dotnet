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
        int[] array2 = Console.ReadLine().Split(' ').Select(int.Parse).ToArray();
        List<int> array3 = new List<int>();
        array3 = array2.ToList();
        foreach(int num in array3){
            if(num >= k){
                Console.WriteLine(num);        
            }
        }
        
    }
}