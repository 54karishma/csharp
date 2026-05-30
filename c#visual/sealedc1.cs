using System;
namespace day6{
sealed class vitual1{
public int a=45;
public void add(){
Console.WriteLine(a);
Console.WriteLine("hi");
}
}
class test:vitual1{
static void Main(){
test t=new test();
t.add();
}
}
}
