string a = "hello";
string b = new string("hello".ToCharArray());
Console.WriteLine(a == b);

object x = a;
object y = b;
Console.WriteLine(x == y);
