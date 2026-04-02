using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Naidis.Osa4.Italiatoit
{
    internal class MainPageIT
    {
        public static void MainItalia(string[] args)
        {
            bool tootab = true;
            Funkt.LaeAndmedFailist();
            while (true)
                Console.WriteLine("Tere tulemast Itaalia restorani");
            Console.WriteLine("1. Laemine anmeid failist ");
            Console.WriteLine("2. Menüü vaatmine ");
            Console.WriteLine("3. Uue toidu lisamine");
            Console.WriteLine("4. Amdmete salvestamine");
            int valik = int.Parse(Console.ReadLine());
            switch (valik)
            {
                case 1:
                    Funkt.LaeAndmedFailist();
                    break;
                case 2:
                    Funkt.ItaaliaRestoran();
                    break;
                case 3:
                    Funkt.LisaUusToit();
                    break;
                case 4:
                    Funkt.SalvestAndmedFaili();
                    break;
                case 5:
                    Funkt.KustutaToit();
                case 6:
                    Funkt.ToiduInformatsioon();
                    break;

            }
        }
    }
}
