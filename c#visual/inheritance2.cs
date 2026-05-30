using System;
namespace hello{
    public class inheritance2:inheritance1{
        public inheritance2():base(40){
            Console.WriteLine("hello hii");
            

        }

        public void mul(){
            Console.WriteLine(a*b);

        }
        static void Main(){
            inheritance2 n=new inheritance2();
            //inheritance1 k = new inheritance1(20);
            n.show();
            n.display();
            n.mul();
        }
    }
}