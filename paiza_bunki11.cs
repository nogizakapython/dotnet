using System;

class Program
{
    static void Main()
    {
        // 自分の得意な言語で
        // Let's チャレンジ！！
        var line = Console.ReadLine();
        var array1 = line.Split(' ');
        int x = Int32.Parse(array1[0]);
        int y = Int32.Parse(array1[1]);
        int z = Int32.Parse(array1[2]);
        if((x >= 10) && (y >= 10)){
            Console.WriteLine("YES");
        } else {
            if(z >= 10){
                Console.WriteLine("YES");
            } else {
                Console.WriteLine("NO");
            }
        }
        //Console.WriteLine("XXXXXX");
    }
}