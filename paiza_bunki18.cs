using System;

class Program
{
    static void Main()
    {
        // 自分の得意な言語で
        // Let's チャレンジ！！
        var line = Console.ReadLine();
        var array1 = line.Split(' ');
        int n = Int32.Parse(array1[0]);
        int a = Int32.Parse(array1[1]);
        int b = Int32.Parse(array1[2]);
        int zero_count = 0;
        if ( n + a + b == 0){
            zero_count += 1;
        }
        if ( n + a - b == 0){
            zero_count += 1;
        }
        if ( n - a + b == 0){
            zero_count += 1;
        }
        if ( n - a - b == 0){
            zero_count += 1;
        }
        if(zero_count > 0){
            Console.WriteLine("YES");
        } else {
            Console.WriteLine("NO");
        }
        //Console.WriteLine("XXXXXX");
    }
}