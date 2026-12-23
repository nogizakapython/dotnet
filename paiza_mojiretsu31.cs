using System;
using System.Linq;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // 自分の得意な言語で
        // Let's チャレンジ！！
        List<char> array1 = new List<char>();
        string calc1 =   Console.ReadLine();
        int n = calc1.Length;
        int ans = 0;
        for(int i = 0;i<n;i++){
            char s = calc1[i];
            if((s == '+') || ( s == '-')){
                array1.Add(s);
            }
        }
        int[] array2 =  calc1.Split('+','-').Select(int.Parse).ToArray();
        int m = array2.Length;
        for(int j = 0;j < m;j++){
            int num1 = array2[j];
            if(j == 0){
                ans += num1;
            } else {
                char p = array1[j-1];
                if(p == '+'){
                    ans += num1;
                } else if ( p == '-'){
                    ans -= num1;
                }
            }
        }
        Console.WriteLine(ans);
    }
}