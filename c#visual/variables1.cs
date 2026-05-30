using System;
namespace hello{
    class variables1{
        int a=30;
        static int b=40;
        const int c=50;
        readonly int d=100;
        static void Main(){
            //a=90;
            b=100;
            //c=200;
            //d=500;
            Console.WriteLine(b);
            Console.WriteLine(c);
            variables1 v1=new variables1();
            Console.WriteLine(v1.a);
            Console.WriteLine(v1.d);
            v1.a=60;
            


        }

    }
}