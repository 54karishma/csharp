using System;
namespace Exceptions{
    public class Exception1{
    public static void Main(){
        try{
            int a=int.Parse(Console.ReadLine());
            int b=int.Parse(Console.ReadLine());
            int z=a/b;
            Console.WriteLine(z);
        }
        catch(DivideByZeroException e){
            Console.WriteLine(e.Message);
            Console.WriteLine("not possible to divide by zero");

        }
        catch(Exception e){
            Console.WriteLine(e.Message);
        }
        finally{
            Console.WriteLine("it will compulsory execute");
        }

        }
    }

}