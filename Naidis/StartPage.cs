using Naidis.Osa2;
using Naidis.Osa3;
using Naidis.Osa4;

namespace Naidis
{
    internal class StartPage
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Osa 1 - 5 ");
            Console.WriteLine("Vali meetod");
            Console.WriteLine("1 - Osa 1");
            Console.WriteLine("2 - Osa 2");
            Console.WriteLine("3 - Osa 3");
            Console.WriteLine("4 - Osa 4");
            Console.WriteLine("5 - Osa 5");

            string valik = Console.ReadLine();
            switch (valik)
            {
                case "1":
                    Osa1.Osa1.Osa1Main();
                    break;
                case "2":
                    Osa2StartPage.Osa2Main();
                    break;
                case "3":
                    Osa3StartPage.Osa3Main();
                    break;
                case "4":
                    Osa4StartPAge.Osa4Main();
                    break;
                case "5":
                    Osa5.Osa5StartPage.Osa5Main();
                    break;
                default:
                    Console.WriteLine("Vale valik. Palun vali 1-5.");
                    break;
            }
        }
    }
}
