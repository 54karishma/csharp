using System;
namespace hello{
    class foreach1{
        static void Main(){
            int[] a=new int[3];
            a[0]=1;
            a[1]=2;
            a[2]=3;
            foreach(int i in a){
                Console.WriteLine(i);
            }
        }
    }
}