using System;
namespace hello{
    class arrays2{
        static void Main(){
            int[] a;
            a=new int[]{1,2,3,4};
            int[] b={6,7,8,9};
            for(int i=0;i<a.Length;i++){
                Console.WriteLine(a[i]);
            }
            for(int j=0;j<b.Length;j++){
                Console.Write(+b[j] +" ");
            }
        }
    }
}