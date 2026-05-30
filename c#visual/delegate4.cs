using System;
namespace day7{
public class cse1{
public delegate void display(string s4);
}
class cse2{
public static void show(display x,string name);
{
x(name);
}
static void Main(String[] args){
show(delegate(string name){
Console.WriteLine(name);
},"ram");
}
}
}