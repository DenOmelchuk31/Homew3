using System.Data;

namespace Homework3
{
    internal class Program
    {
        static void Main()
        {

            Square(3, '%');

            Console.WriteLine("_______________________\n");

            Website site = new Website();
            try
            {
                site.Input();
                site.Print();
            }
            catch(NameException n)
            {
                Console.WriteLine(n.Message);
            }
            catch (UrlException u)
            {
                Console.WriteLine(u.Message);
            }
            catch(ArgumentNullException a)
            {
                Console.WriteLine(a.Message);
            }
            catch(IpException i)
            {
                Console.WriteLine(i.Message);
            }
        }
        static void Square(int size, char symbol)
        {
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    Console.Write(symbol + " ");
                }
                Console.WriteLine();
            }
        }

    }
}
