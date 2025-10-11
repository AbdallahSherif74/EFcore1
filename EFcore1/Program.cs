using EFcore1.Contexts;
using EFcore1.data;

namespace EFcore1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using iti dbContext= new iti();
            bool flag = itiDataSeed.DataSeed(dbContext);
            if (flag)
            {
                Console.WriteLine("Done");
            }
            else {

                Console.WriteLine("Failed");
            }

        }
    }
}
