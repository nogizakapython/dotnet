using System;

class Program
{
    static void Main()
    {
        // 自分の得意な言語で
        // Let's チャレンジ！！
        string s1 = Console.ReadLine();
        string t1 = Console.ReadLine();
        int n = s1.Length;
        int m = 0;
        string ans = "";
        for(int i = n -1 ; i >= 0;i--){
           
            int s = s1[i] - '0';
            int t = t1[i] - '0';
            int j = 0;
            if(m + s + t >= 10){
                j = m + s + t - 10;
                m = 1;
            } else {
                j = m + s + t;
                m = 0;
            }
           
            ans = (char)( j + '0') + ans;
            
        }
        if(m == 1){
            ans = (char)( m + '0') + ans;
        }
        Console.WriteLine(ans);
    }
}