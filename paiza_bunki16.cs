using System;

class Program
{
    static void Main()
    {
        // 自分の得意な言語で
        // Let's チャレンジ！！
        int n = Int32.Parse(Console.ReadLine());
        if((n % 3 ==0) && (n % 5 == 0)){
            Console.WriteLine("FizzBuzz");
        } else if (n % 3 == 0){
            Console.WriteLine("Fizz");
        } else if (n % 5 == 0){
            Console.WriteLine("Buzz");
        } else {
            Console.WriteLine(n);
        }    
    }
}