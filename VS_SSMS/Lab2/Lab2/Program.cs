class Hello
{
    static public void Printdata(int n1, int n2)
    {
        Console.Write("Sum of " + n1 + " and " + n2 + " is " + (n1 + n2));
    }
    public void PrinSum(int sum)
    {
        Console.WriteLine("Sum is " + sum);
    }
}
class Notmain
{
    int n1,n2;
    int Getdata()
    {
        Console.Write("Enter a number 1 : ");
        n1 = Convert.ToInt32(Console.ReadLine());
        Console.Write("Enter a number 2 : ");
        n2 = Convert.ToInt32(Console.ReadLine());
        return (n1+n2);
    }
    static void Main()
    {
        Hello hello = new Hello();
        Notmain h = new Notmain();
        int sum = h.Getdata();
        hello.PrinSum(sum);
    }
}