using System;
namespace hello{
    public  class acessmodifies1{
        private void test1(){
            Console.WriteLine("this is private modifier");
        }
        protected void test2(){
            Console.WriteLine("this is protected modifier");
        }
        internal void test3(){
            Console.WriteLine("this is internal modifier");

        }
        protected internal void test4(){
            Console.WriteLine("this is protected internal modifier");
        }
        public void test5(){
            Console.WriteLine("this is  public modifier");
        }
        static void Main(){
            acessmodifies1 a=new acessmodifies1();
            a.test1();
            a.test2();
            a.test3();
            a.test4();
            a.test5();

        }
    }
}