using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oraifeladat_szofteszt
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            

            List<double> S = new List<double>();
            List<double> M = new List<double>();
            List<double> L = new List<double>();
            int sdarab = 0;
            int mdarab = 0;
            int ldarab = 0;
            bool nem_nulla = true;

            while (nem_nulla)
            {
                Console.WriteLine("Adja meg a csomag súját");
                double adat = Convert.ToDouble(Console.ReadLine());
                if (adat == 0)
                {
                    nem_nulla = false;

                }
                else if (adat < 5.1)
                {
                    S.Add(adat);
                }
                else if (adat < 15.1)
                {
                    M.Add(adat);
                }
                else if (adat <= 30)
                {
                    L.Add(adat);
                }
                
                else
                {
                    Console.WriteLine("A csomag túl nehéz a szállításhoz");
                }
                
            }

            
            for (int i = 0; i < S.Count; i++)
            {
                sdarab++;

            }
            for (int i = 0; i < M.Count; i++)
            {
                mdarab++;

            }
            for (int i = 0; i < L.Count; i++)
            {
                ldarab++;

            }
            Console.WriteLine($"{sdarab} S csomag érkezett");
            Console.WriteLine($"{mdarab} M csomag érkezett");
            Console.WriteLine($"{ldarab} L csomag érkezett");

        }
    }
}
