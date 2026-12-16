using System;

class Program
{
    static void Main()
    {
        // 自分の得意な言語で
        // Let's チャレンジ！！
        var line = Console.ReadLine();
        bool isUpper = char.IsUpper(line[0]);
        if(isUpper){
            Console.WriteLine("YES");
        } else {
            Console.WriteLine("NO");
        }    
    }
}