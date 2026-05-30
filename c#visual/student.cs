
using System;
using System.Linq.Expressions;
namespace student{
    public class student:person{
        int class1=Convert.ToInt32(Console.ReadLine());
        float fee=Convert.ToInt32(Console.ReadLine());
        float grade=Convert.ToInt32(Console.ReadLine());
        static void Main(string[] args){
            student s1=new student();
            Console.WriteLine(s1.class1);
            Console.WriteLine(s1.fee);
            Console.WriteLine(s1.grade);
        }


    }
}