using System;
namespace hello{
    class foreach2{
        static void Main(){
            int[][] a=new int[][]
            {
                new int[]{1,2,3},
                new int[]{4,5,6}
            };
            foreach(int[] innerarray in a){
                foreach(int i in innerarray){
                    Console.Write(i+ " ");

                }
                Console.WriteLine();
                
            }
        }
    }
}