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
        bool flag1 = false;
        for(int i=1;i<n;i++){
            int y = array1[i-1];
            int t = array1[i];
            if(y - t >= 10){
                flag1 = true;
                Console.WriteLine(i+1);
                break;
            }
        }
        if(flag1 == false){
            Console.WriteLine(-1);    
        }
        
    }
}