using System;
namespace hello{
    class operators{
        static void Main(){
            int a=10;
            int b=20;
            if(a==b){
                Console.WriteLine("equal");
            
            }
            if(a!=b){
                Console.WriteLine("not equal");
        
            }
            if(a==10 && b==20){
                Console.WriteLine("both are true");
            }
            if (a==10 && b==30){
                Console.WriteLine("if any one is false total is false");
            }
            if(a==10 || a==30){
                Console.WriteLine("if ant is true then totally is true");
            }
        }
    }
}