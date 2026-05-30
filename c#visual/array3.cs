using System;
namespace hello{
    class array3{
        static void Main(){
            int[][] a=new int[][]{
                new int[]{1,2},
                new int[]{3,4},
                new int[]{5,6}};
            for(int i=0;i<a.Length;i++){
                for(int j=0;j<a[i].Length;j++){
                    Console.Write(a[i][j] +" ");
                }
                Console.WriteLine();
            }

        }
            

        }
    }
