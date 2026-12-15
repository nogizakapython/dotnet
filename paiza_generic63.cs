using System;
using System.Linq;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // 自分の得意な言語で
        // Let's チャレンジ！！
        var data = Console.ReadLine();
        var array1 = data.Split(' ');
        int n = Int32.Parse(array1[0]);
        int a = Int32.Parse(array1[1]);
        int b = Int32.Parse(array1[2]);
        int dis = 0;
        List<string> array2 = new List<string>();
        for(int i=0;i<n;i++){
            string d = Console.ReadLine();
            array2.Add(d);
        }
        string plot1 = array2[a-1];
        var array3 = plot1.Split(' ');
        int x1 = Int32.Parse(array3[0]);
        int y1 = Int32.Parse(array3[1]);
        
        
        
        string plot2 = array2[b-1];
        var array4 = plot2.Split(' ');
        int x2 = Int32.Parse(array4[0]);
        int y2 = Int32.Parse(array4[1]);
        dis = Math.Abs(x2-x1) + Math.Abs(y2 - y1);
        Console.WriteLine(dis);
    }
}