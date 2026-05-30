using System;
namespace day6{
sealed class nestedclass{
public virtual void show(){
Console.WriteLine("hello");
}

public class nested2{
public override void show(){
Console.WriteLine("good");
}
}
}
class nested3{
public static void Main(){
//nestedclass.nested2 n=new nestedclass.nested2();
//n.add();
nestedclass n1=new nestedclass();
n1.add()
}
}
}

