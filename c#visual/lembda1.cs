using System;
namespace hello{
    class lambda1{
        public delegate void Show(int a);
        static void Main(){
            Show s = (a) => {
                Console.WriteLine(a);

            };
            s(10);
            


        }
    }
}