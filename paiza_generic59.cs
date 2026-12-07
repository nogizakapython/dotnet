using System;
using System.Linq;
class Program
{
    static void Main()
    {
        // 自分の得意な言語で
        // Let's チャレンジ！！
        int n = Int32.Parse(Console.ReadLine());
        int[] array1 = Console.ReadLine().Split(' ').Select(int.Parse).ToArray();
        foreach(int num in array1){
            if(num >= 5){
                Console.WriteLine(num);        
            }
        }
        
    }
}