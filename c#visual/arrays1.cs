using System;
namespace hello{
    class arrays1{
        static void Main(){
            int[] a=new int[3];
            a[0]=3;
            a[1]=7;
            a[2]=10;
            for(int i=0;i<a.Length;i++){
                Console.WriteLine(a[i]);
            }
        }
    }
}