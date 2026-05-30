using System;
namespace hello{
    public class inheritance1{
        public int a=20;
        public int b=30;
        public inheritance1(int a){
            Console.WriteLine("this is consttructor" +a);
        
        }
        public void show(){
            Console.WriteLine(a+b);

        }
        public void display(){
            Console.WriteLine(a-b);
        }
        

    }
}