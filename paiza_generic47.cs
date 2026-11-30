using System;
using System.Linq;

class Program
{
    static void Main()
    {
        // 自分の得意な言語で
        // Let's チャレンジ！！
        string[] array1 = Console.ReadLine().Split(' ').ToArray();
        foreach(string s in array1){
            Console.WriteLine(s);
        }    
    }
}