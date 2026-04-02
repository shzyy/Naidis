using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Naidis.Osa2
{
    internal class Osa2StartPage
    {
        public static void Osa2Main()
        {
            Console.WriteLine("Osa 2 - Funktsioonid");
            Console.WriteLine("Vali meetod");
            Console.WriteLine("1 - Juku");
            Console.WriteLine("2 - Pinginaabrid");
            Console.WriteLine("3 - RemondiKalk");
            Console.WriteLine("4 - Soodustus");
            Console.WriteLine("5 - Temperatuur");
            Console.WriteLine("6 - InimPikkus");
            Console.WriteLine("7 - InimPikkusJaSugu");
            Console.WriteLine("8 - PoesOstetudAsjad");
            string valik = Console.ReadLine();
            switch (valik)
            {
                case "1":
                    Funkt.Juku();
                    break;
                case "2":
                    Funkt.Pinginaabrid();
                    break;
                case "3":
                    Funkt.RemondiKalk();
                    break;
                    case "4":
                        Funkt.soodustus();
                    break;
                    case "5":
                        Funkt.temperatuur();
                    break;
                    case "6":
                        Funkt.inimPikkus();
                    break;
                    case "7":
                        Funkt.inimPikkusJaSugu();
                    break;
                    case "8":
                        Funkt.poesOstetudAsjad();
                    break;
                default:
                    Console.WriteLine("Vale valik. Palun vali 1-8.");
                    break;
            }
        }
    }
}
