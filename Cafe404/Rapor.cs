using System;
using System.Collections.Generic;
using System.Text;

namespace Cafe404
{
    public class Rapor
    {
        public void RaporuGoster(Siparis siparis)
        {
            Console.WriteLine("======= GUN SONU RAPORU =======");

            Console.WriteLine($"Toplam Siparis: {siparis.ToplamSiparis}");

            Console.WriteLine($"Toplam Kazanc: {siparis.ToplamTutar} TL");

            Console.WriteLine("===============================");
        }
    }
}
