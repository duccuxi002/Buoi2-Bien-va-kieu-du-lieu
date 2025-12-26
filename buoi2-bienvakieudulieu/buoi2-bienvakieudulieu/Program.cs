using System.Runtime.CompilerServices;
using System.Text;

namespace buoi2_bienvakieudulieu
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.OutputEncoding = Encoding.UTF8;
            //Console.InputEncoding = Encoding.UTF8;
            //char a = 'G';
            //int i = 89;
            //short s = 56;
            //long l = 4564;
            //uint ui = 95;
            //ushort us = 76;
            //ulong ul = 3624573;
            //double d = 34.567839023;
            //float f = 12.345F;
            //decimal dec = 34.5678390234567890123456789M;
            //string str = "Hello";

            //Console.WriteLine("Char: " + a);
            //Console.WriteLine("integer"+i);
            //Console.WriteLine("short"+s);
            //Console.WriteLine("long"+l);
            //Console.WriteLine("unsigned integer"+ui);
            //Console.WriteLine("double" + d);
            //Console.WriteLine("float" + f);
            //Console.WriteLine("decimal" + dec);
            //Console.WriteLine("n");
            //string name;
            //string address;
            //int age;

            //Console.Write("Nhập tên của bạn :");
            //name = Console.ReadLine();
            //Console.Write("Nhập địa chỉ của bạn :");
            //address = Console.ReadLine();
            //Console.Write("Nhập tuổi của bạn :");
            //age = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine("Tên của bạn là :{0}", name);
            //Console.WriteLine("Địa chỉ của bạn là :{0}", address);
            //Console.WriteLine("Năm nay bạn :{0} tuổi", age);
            //int box = 10;
            //int box2 = box;
            //Console.WriteLine(box2);
            //box = 20;
            //Console.WriteLine(box2);

            unsafe
 {
                // Khai báo biến
                int n = 10;
                TestPointer<int>(n);



            }
          void TestPointer<T>(T a)
            {
                unsafe
                {
                    int b = Unsafe.As<T, int>(ref a);
                    int* p =&b;
                    Console.WriteLine("Value of x: {0}", a);
                    Console.WriteLine("Address of x: {0}", (int)p);
                    *p = 20;
                    Console.WriteLine("New value of x: {0}", a);
                }
            }
        }
    }
}
