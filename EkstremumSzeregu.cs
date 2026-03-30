using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjektNr1_Gyrya_PL77551
{
    public static class EkstremumSzeregu
    { // deklaracja dwóch metod: MinSx, MaxSx
        public static float MinSx(float[,] TWS)
        { // pierwsze ustawienie wartości Min

            if (TWS == null || TWS.GetLength(0) == 0 || TWS.GetLength(1) <= 1)
                throw new ArgumentException("Tablica TWS nie jest poprawnie zainicjalizowana");

            float WartMin = TWS[0, 1];

            // szukamy elementy mniejszego
            for (int i = 1; i < TWS.GetLength(0); i++)
                if (WartMin > TWS[i, 1])
                    WartMin = TWS[i, 1];

            // zwrotne przekazanie wartości elementu MIN
            return WartMin;
        }
        public static float MaxSx(float[,] TWS)
        {
            float WartMax = TWS[0, 1];
            // szukamy elementu większego od WartMax
            for (int i = 1; i < TWS.GetLength(0); i++)
                if (WartMax < TWS[i, 1])
                    WartMax = TWS[i, 1];
            // zwrotne rzekazania wartości mx
            return WartMax;
        }
    }
}
