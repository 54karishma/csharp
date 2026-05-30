using System;
namespace hello{
    class constructors1{
        private int a;
        private int b;

        static constructors1(){
            Console.WriteLine("this is static constructor");
        }
        public constructors1(){
            Console.WriteLine("this is non static constructor");
        }
        public constructors1(int a){
            Console.WriteLine("paremeterized constructor");
            Console.WriteLine(a);
        }
        public constructors1(int a,int b){
            this.a=a;
            this.b=b;
            Console.WriteLine("Overloading is possible");
            Console.WriteLine(a);
        }
        public constructors1(constructors1 t)
        {
            a=t.a;
            b=t.b;
            Console.WriteLine("copied constructor");
            Console.WriteLine(a);
            Console.WriteLine(b);

        }
        static void Main(String[] args){
           constructors1 c=new constructors1();
            constructors1 c1=new constructors1(10);
            constructors1 c2=new constructors1(20,30);
            constructors1 c3=new constructors1(c2);

        }
    }
}