using System;
using System.Numerics;


class Program
{
    static void Main()
    {
        // 自分の得意な言語で
        // Let's チャレンジ！！
        string s1 = Console.ReadLine();
        string s2 = Console.ReadLine();
        int n = s1.Length;
        string ans = "";
        for(int i = 0; i< n;i++){
            int p = s1[i] - '0';
            int q = s2[i] - '0';
            ans = ans + (char)(p + q + '0');
        }
        Console.WriteLine(ans);
    }
}