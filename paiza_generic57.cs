using System;
using System.Linq;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // 自分の得意な言語で
        // Let's チャレンジ！！
        int[] array1 = new int[]{1,3,5,1,2,3,6,6,5,1,4};
        int[] array2 = array1.Distinct().ToArray();
        List<int> array3 = new List<int>();
        array3 = array2.ToList();
        array3.Sort();
        foreach(int num in array3){
            Console.WriteLine(num);
        }
        //Console.WriteLine("XXXXXX");
    }
}