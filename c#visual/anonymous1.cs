using System;
namespace hello{
    class anonymous1{
        public delegate void Show(int a, int b);
        static void Main(){
            Show s=delegate(int a,int b){
                Console.WriteLine(a+b);
            };
            s(20,30);

        }
    }
}