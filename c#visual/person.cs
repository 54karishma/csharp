
using System;
using System.ComponentModel.DataAnnotations;
namespace student{
    public class person{
        int id=Convert.ToInt32(Console.ReadLine());
        
        string name=Console.ReadLine();
        string address=Console.ReadLine();
        string phone=Console.ReadLine();
        static void Main(String[] args){
            person s=new person();
            
            Console.WriteLine(s.id);
            Console.WriteLine(s.name);
            Console.WriteLine(s.address);
            Console.WriteLine(s.phone);
        }

    }
}