using System;

class Program
{
    static void Main()
    {
        // 自分の得意な言語で
        // Let's チャレンジ！！
        var data = Console.ReadLine();
        var array1 = data.Split(' ');
        int A = Int32.Parse(array1[0]);
        int B = Int32.Parse(array1[1]);
        if((A >= 10) && (!(B >= 10))){
            Console.WriteLine("YES");
        } else {
            Console.WriteLine("NO");
        }    
    }
}