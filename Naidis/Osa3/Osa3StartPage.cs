using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Naidis.Osa3
{
    internal class Osa3StartPage
    {
        public static void Osa3Main()
        {
            Console.WriteLine("Osa 3 - Andmetüübid ja algoritmid");
            Console.WriteLine("Vali meetod");
            Console.WriteLine("1 - JuhuslkiudRuudud");
            Console.WriteLine("2 - ostaElevantAra ");
            Console.WriteLine("3 - arvumang");
            Console.WriteLine("4 - SuurimNeliarv");
            Console.WriteLine("5 - Korrutustabel");
            Console.WriteLine("6 - Opilastegmangimine");
            Console.WriteLine("7 - ArvudeRuudud");
            Console.WriteLine("8 - PosJaNeg");
            Console.WriteLine("9 - KeskSuuremad");
            Console.WriteLine("10 - KoigeSuuremaOtsing");
            Console.WriteLine("11 - PaarisjaPaaritu");
            Console.WriteLine("12 - arvuAnaluus ");
            Console.WriteLine("13 - SõnadePikkus");

            string valik = Console.ReadLine();
            switch (valik)
            {
                case "1":
                    FunktOsa3.JuhuslkiudRuudud();
                    break;
                case "2":
                    FunktOsa3.ostaElevantAra();
                    break;
                case "3":
                    FunktOsa3.arvumang();
                    break;
                case "4":
                    FunktOsa3.SuurimNeliarv();
                    break;
                case "5":
                    
                    break;
                case "6":
                    FunktOsa3.Opilastegmangimine();
                    break;
                case "7":
                    FunktOsa3.ArvudeRuudud();
                    break;
                case "8":
                    FunktOsa3.PosJaNeg();
                    break;
                case "9":
                    FunktOsa3.KeskSuuremad();
                    break;
                case "10":
                    FunktOsa3.KoigeSuuremaOtsing();
                    break;
                case "11":
                    FunktOsa3.PaarisjaPaaritu();
                    break;
                case "12":
                    
                    break;
                default:
                    Console.WriteLine("Vale valik. Palun vali 1-13.");
                    break;

            }
        }

    }
}
