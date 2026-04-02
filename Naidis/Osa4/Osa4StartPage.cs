using Naidis.Osa4.Italiatoit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Naidis.Osa4
{
    internal class Osa4StartPAge
    {
        public static void Osa4Main()
        {
            Console.WriteLine("Osa 4 - Failid");
            Console.WriteLine("Vali meetod");
            Console.WriteLine("1 - tekstisisestamine");
            Console.WriteLine("2 - Tekstilugemine");
            Console.WriteLine("3 - Ridade_lugemine");
            Console.WriteLine("4 - listi_muutmine");
            Console.WriteLine("5 - Otsing");
            Console.WriteLine("6 - Listisalvestamine");
            Console.WriteLine("------------------------------");
            Console.WriteLine("7 - ItaliaToit ");
            string valik = Console.ReadLine();
            switch (valik)
            {
                case "1":
                    Funkt.tekstisisestamine();
                    break;
                case "2":
                    Funkt.Tekstilugemine();
                    break;
                case "3":
                    Console.WriteLine("Sisesta faili nimi: ");
                    string file = Console.ReadLine();
                    Funkt.Ridade_lugemine(file);
                    break;
                    case "4":
                        Funkt.listi_muutmine("test.txt");
                        break;
                    case "5":
                        Funkt.Otsing("test.txt");
                        break;
                    case "6":
                        Funkt.Listisalvestamine("test.txt");
                        break;
                    case "7":
                        MainPageIT.MainItalia(new string[0]);
                        break;
                default:
                    Console.WriteLine("Vale valik. Palun vali 1-7.");
                    break;
            }
        }
    }
}
