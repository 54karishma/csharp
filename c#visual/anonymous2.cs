using System;
namespace hello{
    class anonymous2{
        public delegate string Show(string s);
        static void Main(){
            Show s1=delegate(string s){
                return s;
               


            };
            string result=s1("komma");
            Console.WriteLine(result);
        
        }
    }
}