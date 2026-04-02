using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Naidis.Osa5
{
    internal class Osa5StartPage
    {
        public static void Osa5Main()
        {           
            Console.WriteLine("Osa 5 - OOP");
            Console.WriteLine("Vali meetod");
            Console.WriteLine("1 - KaloriKalkulaator");
            Console.WriteLine("2 - MaardikTest");
            Console.WriteLine("3 - Loom klass");
            Console.WriteLine("4 - Pank klass");
            Console.WriteLine("5 - Raamatukogu klass");
            Console.WriteLine("6 - Lemmikloomad klass");
            Console.WriteLine("7 - ValuutaKalkulaator");
            Console.WriteLine("8 - array_naide");
            Console.WriteLine("9 - Tuple");
            Console.WriteLine("10 - LinkedList");
            Console.WriteLine("11 - sõnatlik");
            Console.WriteLine("0 - välja");
            string valik = Console.ReadLine();
            switch (valik)
            {
                case "1":
                    Funkt.KaloriKalkulaator();
                    break;
                case "2":
                    Funkt.MaardikTest();
                    break;
                case "3":
                    Funkt.Opilased();
                    break;
                case "4":
                    Funkt.Filmid();
                    break;
                case "5":
                    Funkt.MassiivStatistika();
                    break;
                    case "6":
                        Funkt.Lemmikloomad();
                        break;
                        case "7":
                            Funkt.ValuutaKalkulaator();
                            break;
                    case"8":
                        Funkt.array_naide();
                        break;
                    case "9":
                        Funkt.Tuple();
                        break;
                    case "10":
                        Funkt.LinkedList();
                        break;
                    case "11":
                        Funkt.sonatlik();
                        break;
                    case "0":
                        return;
                default:
                    Console.WriteLine("Vale valik. Palun vali 1-11 või 0.");
                    break;
            }
        }
    }
}
