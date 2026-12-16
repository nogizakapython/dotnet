using System;
using System.Linq;

class Program
{
    static void Main()
    {
        // 自分の得意な言語で
        // Let's チャレンジ！！
        int[] array1 = Console.ReadLine().Split(' ').Select(int.Parse).ToArray();
        if((array1[0] >= 10) || (array1[1] >= 10)){
            Console.WriteLine("YES");
        } else {
            Console.WriteLine("NO");
        }    
    }
}