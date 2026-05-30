using System;
namespace hello{
    class delegate1{
        public delegate void add2(int a,int b);
        public delegate void sub2(int a,int b);
        public void add(int a,int b){
            Console.WriteLine(a+b);

        }
        public void sub(int a,int b){
            Console.WriteLine(a-b);
        }
        static void Main(){
            delegate1 d=new delegate1();
            add2 a=new add2(d.add);
            sub2 s=new sub2(d.sub);
            a(12,15);
            s(90,80);

        }

    }
}