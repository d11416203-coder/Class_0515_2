using System.Numerics;

namespace Class_0515_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IName p1 = new Person();

            Console.WriteLine(p1.GetName());


            IName p3 = new Student();
            Console.WriteLine(p3.GetName());

        }
    }
}
