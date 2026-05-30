using System;
namespace hello{
    class delegate2{
        public delegate void mul2(int a,int b);
        public void mul(int a,int b){
            Console.WriteLine(a*b);
            Console.WriteLine(a-b);


        }
        public void multi(int a,int b){
            Console.WriteLine(a+b);
            Console.WriteLine(a/b);
        }
        static void Main(){
            delegate2 d=new delegate2();
            mul2 m=new mul2(d.mul);
            m += d.multi;
            m(23,20);
        }
    }
}