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
        int gu_count = 0;
        int ki_count = 0;
        foreach(int num in array1){
            if(num % 2 == 0){
                gu_count += 1;
            } else {
                ki_count += 1;
            }
        }
        
        Console.WriteLine(gu_count.ToString() + " " + ki_count.ToString());
    }
}