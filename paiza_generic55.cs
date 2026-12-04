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
        string[] array1 = Console.ReadLine().Split(' ').ToArray();
        List<string> array2 = new List<string>{};
        array2 = array1.ToList();
        array2.Sort();
        
        foreach(string s in array2){
            Console.WriteLine(s);    
        }
        
    }
}