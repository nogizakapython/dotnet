using System;

class Program
{
    static void Main()
    {
        // 自分の得意な言語で
        // Let's チャレンジ！！
        int n = Int32.Parse(Console.ReadLine());
        if( n % 7 == 1){
            Console.WriteLine("Sun");
        } else if (n % 7 == 2){
            Console.WriteLine("Mon");
        } else if (n % 7 == 3){
            Console.WriteLine("Tue");
        } else if (n % 7 == 4){
            Console.WriteLine("Wed");
        } else if (n % 7 == 5){
            Console.WriteLine("Thu");
        } else if (n % 7 == 6){
            Console.WriteLine("Fri");
        } else if (n % 7 == 0){
            Console.WriteLine("Sat");
        }
        //Console.WriteLine("XXXXXX");
    }
}