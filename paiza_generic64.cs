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
        List<int> array1 = new List<int>();
        array1.Add(0);
        array1.Add(1);
        for(int i=2;i<n;i++){
            int a = array1[i-2];
            int b = array1[i-1];
            int c = a + b;
            array1.Add(c);
        }
        foreach(int d in array1){
            Console.WriteLine(d);
        }
        //Console.WriteLine("XXXXXX");
    }
}