using System;
using System.Linq;

class Program
{
    static void Main()
    {
        // 自分の得意な言語で
        // Let's チャレンジ！！
        int n = Int32.Parse(Console.ReadLine());
        string[] array1 = Console.ReadLine().Split(' ').ToArray();
        for(int i = 0;i < n; i++){
            Console.WriteLine(array1[i]);
        }
        //Console.WriteLine("XXXXXX");
    }
}