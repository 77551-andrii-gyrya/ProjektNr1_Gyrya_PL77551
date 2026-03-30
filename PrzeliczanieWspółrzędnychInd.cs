using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static ProjektNr1_Gyrya_PL77551.Indywidualny;


namespace ProjektNr1_Gyrya_PL77551
{
    public static class PrzeliczanieWspółrzędnychInd
    {  // ma udostępnic metody WSPX i WspY dla odwzorowania punktów powierzchni
        // rzecywistej na powierczni graficznej: BitMapie
        // deklaracja współczynników skalowania i przesunięcia układy współrzędnych
        static float Sx, Sy;
        private static float Dx, Dy;
        // deklaracje opisuję powierzchnię graficzną (na Bitmapie)
        static int Xe_max, Xe_min, Ye_max, Ye_min;
        // deklaracja właściwości opisujących rozmiar powierzchni rzeczywistej

        public static float Xmax
        {
            get;
            private set;
        }
        public static float Xmin
        {
            get;
            private set;
        }
        public static float Ymax
        {
            get;
            private set;
        }
        public static float Ymin
        {
            get;
            private set;
        }

        public static void UstalWspółrzędne(float Xd, float Xg, float[,] TWS)
        {
            // ustalenie wartości dla zadeklarowanych właściwości: Xmin, Xmax, Ymin, Ymax
            Xmin = Xd;
            Xmax = Xg;
            Ymin = EkstremumSzeregu.MinSx(TWS);
            Ymax = EkstremumSzeregu.MaxSx(TWS);

            // zabezpieczenie przed dzieleniem przez 0
            if (Ymin == Ymax)
            {
                Ymin -= 1.0F;
                Ymax += 1.0F;
            }

            if (Xmin == Xmax)
            {
                Xmin -= 1.0F;
                Xmax += 1.0F;
            }

            // wyznaczenie rozmiaru powirzcni graficznej
            Xe_min = Margines;
            Xe_max = SzerokoscRysownicy - Margines;
            Ye_min = Margines;
            Ye_max = WysokowscRysownicy - Margines;

            // wyznaczenie wartości wspólczynników skali i przesunięcia
            Sx = (float)(Xe_max - Xe_min) / (Xmax - Xmin);
            Dx = Xe_min - Xmin * Sx;

            Sy = (float)(Ye_max - Ye_min) / (Ymax - Ymin);
            Dy = Ye_max + Ymin * Sy;
        }

        // implementacja metod odwzorowania współrzędnych z powierzchni rzeczywistej na powierzcnię graficzną

        public static int WspX(float x)
        {
            return (int)(Sx * x + Dx);
        }

        public static int WspY(float y)
        {
            return (int)(Dy - Sy * y);
        }
        // koniec klasy statycznej: Przeliczanie współrzędnych
    }
}
