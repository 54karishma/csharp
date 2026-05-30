//after reimplementing we only gettingbthe child methods in case we want parent classes ewe use the parent instances to call the parent methods after overrideing also.
using System;
namespace ploymorphism{
    class polymorphism2{
        public void hello(){
            Console.WriteLine("this parent method");

        }
        public virtual void test(){
            Console.WriteLine("this test parents method");

        }
        public void show(){
            Console.WriteLine("implementing method hiding");
        }
        class child1:polymorphism2{
            public void hello(string name){                                   //method overloading
                Console.WriteLine("this child class hello method" +name );
            }
            public override void test()                                               //method overriding is possible only we define the method as virtual
            {
                Console.WriteLine("this is override of parent class to child classes");
            }
            public new void show(){                                                    //method hiding 
                Console.WriteLine("method hiding is possible we use just a new keyword");
            }
            public static void Main(){
                polymorphism2 p=new polymorphism2();
                p.hello();
                p.test();
                p.show();


                child1 c=new child1();
                c.hello("komma");
                c.test();
                c.hello();
                c.show();


            }


        }

    }
}