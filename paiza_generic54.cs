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
        List<string> array2 = array1.ToList();
        array2.Sort();
        foreach(string s in array2){
            Console.WriteLine(s);    
        }
        
    }
}