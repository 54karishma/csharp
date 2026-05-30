using System;
namespace hello{
    class forloop1{
        static void Main(){
            for(int i=1;i<10;i++){
                if(i==4){
                    //break;
                    continue;
                }
                Console.WriteLine(i);
            }

        }
        
        
    }
}