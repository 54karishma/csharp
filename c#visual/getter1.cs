using System;
namespace day4{
class copycon1{
private string name;
private int marks;
public copycon1(string name,int marks){
this.name=name;
this.marks=marks;
}
public copycon1(copycon1 t){
name=t.name;
marks=t.marks;
}
public string Display{
get{
return "my name is"+name+"my marks are"+marks.ToString()
}
}
public static void Main(){
copycon1 t2=new copycon1("ram",90);
copycon1 t3=new copycon1(t2);
Console.WriteLine(t3.display);
}
}
}
 



