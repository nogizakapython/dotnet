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
        List<int> array2 = new List<int>();
        array2 = array1.ToList();
        double avg1 = array2.Average();
        foreach(int num in array2){
            if(num >= avg1){
                Console.WriteLine(num);
            }
        }
        //Console.WriteLine("XXXXXX");
    }
}