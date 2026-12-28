using System;
using System.Linq;

class Program
{
    static void Main()
    {
        // 自分の得意な言語で
        // Let's チャレンジ！！
        int n = Int32.Parse(Console.ReadLine());
        var data1 = Console.ReadLine();
        var data2 = Console.ReadLine();
        int[] array1 = data1.Split(' ').Select(int.Parse).ToArray();
        int[] array2 = data2.Split(' ').Select(int.Parse).ToArray();
        int count = 0;
        for(int i = 0;i < n; i++){
            if(array1[i] == array2[i]){
                count += 1;
            }
        }
        Console.WriteLine(count);
    }
}