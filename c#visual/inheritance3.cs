using System;
//using System.Security.Cryptography.X509Certificates;
namespace hello{
    class inheritance3{
        public void person(){
            int id=Convert.ToInt32(Console.ReadLine());
            int phone=Convert.ToInt32(Console.ReadLine());
            string address=Console.ReadLine();
            string name=Console.ReadLine();
            Console.WriteLine("name is " +name);
            Console.WriteLine("phone number is "+phone); 
            Console.WriteLine("address is "+address);
            Console.WriteLine("id is "+id);
        }
            static void Main(){
                inheritance3 n=new inheritance3();
                n.person();
            }




            
        }
    }
