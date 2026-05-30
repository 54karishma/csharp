using System;
namespace hello{
    class dyn{
        static void Main(){
            String s=Console.ReadLine();
            int i=Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("your name is:"+s);
            Console.WriteLine("your name{0}, age {1}",s,i);

        }
    }
}