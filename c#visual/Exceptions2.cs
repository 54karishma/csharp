using System;
namespace Exception2{
    public class Exceptions2{
        public static void Main(){
             try{
            int a=int.Parse(Console.ReadLine());
            int b=int.Parse(Console.ReadLine());
            
            if(b%2!=0){
                throw new ApplicationException("not to divide by oddd numbers");

            }
            int z=a/b;
            Console.WriteLine(z);
        }
        catch(DivideByZeroException e){
            Console.WriteLine(e.Message);
            Console.WriteLine("not possible to divide by zero");

        }
       //catch(Exception e){
        //    Console.WriteLine(e.Message);
        //} 
        finally{
            Console.WriteLine("it will compulsory execute");
        }

        }
    }

}