using System;

class Program
{
    static void Main()
    {
        // 自分の得意な言語で
        // Let's チャレンジ！！
        int n = Int32.Parse(Console.ReadLine());
        for(int i=0 ; i < n;i++){
            var data = Console.ReadLine();
            var array1 = data.Split(' ');
            int x1 = Int32.Parse(array1[0]);
            int y1 = Int32.Parse(array1[1]);
            int dis = Math.Abs(x1 - 2) + Math.Abs(y1 - 3);
            Console.WriteLine(dis);
        }
        //Console.WriteLine("XXXXXX");
    }
}