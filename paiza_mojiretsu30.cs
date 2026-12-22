using System;

class Program
{
    static void Main()
    {
        // 自分の得意な言語で
        // Let's チャレンジ！！
        string s1 = Console.ReadLine();
        int t = Int32.Parse(Console.ReadLine());
        int n = s1.Length;
        int m = 0;
        int p = 0;
        string ans = "";
        for(int i=n-1; i >= 0;i--){
            int s = s1[i] - '0';
            
            p = s * t + m;
            if(p >= 10){
                
                m = p / 10;
                p = p % 10;
            } else if(t == 0){
                ans = "0";
                break;
            } else {
                m = 0;
            }
            ans = (char)(p + '0') + ans;
            //Console.WriteLine(ans);
        }
        if(m > 0){
            ans = (char)(m + '0') + ans;
        }
        Console.WriteLine(ans);
    }
}