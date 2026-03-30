using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
// dodanie nowowej przestreni nazw dla grafiki 2D
using System.Drawing.Drawing2D;

namespace ProjektNr1_Gyrya_PL77551
{
    public partial class Laboratorium : Form
    {
        public const int Margines = 20;
        public int PromieńKulki = 10;

        // deklaracje publiczne dla innych komponentów (Klasy statycznej : PrzeliczenieWspolrzednych)
        public static Laboratorium UchwytFormularza;
        public float Xd, Xg;
        public float[,] TWS;
        static public int SzerokoscRysownicy, WysokowscRysownicy;
        // deklaracje zmiennych identyfikuj acych położenia obiektu animowanego
        int IndexPołozeniaKulki, MaxIndexuPołożeniaKulki;
        float h;
        // dla działania zmiany koloru wykresu
        Color KolorLiniiToru = Color.Red;

        private void timer1_Tick(object sender, EventArgs e)
        {
            // indetyfikacja położenia kulki
            if (IndexPołozeniaKulki >= MaxIndexuPołożeniaKulki)
                IndexPołozeniaKulki = 0;
            else
                IndexPołozeniaKulki++;
            // odświeżenie powierzchni
            pbRysownica.Refresh();
        }

        bool PobranieDanychWejściowych(out float Xd, out float Xg, out float h)
        { // na potrzeby szybkiego  uruchomienia animacji przyjmujemy
            Xd = 0; Xg = 0; h = 0;
            errorProvider1.Clear();

            if (!float.TryParse(txtXd.Text, out Xd))
            {
                errorProvider1.SetError(txtXd, "ERROR: Błędna wartość Xd");
                return false;
            }

            if (!float.TryParse(txtXg.Text, out Xg))
            {
                errorProvider1.SetError(txtXg, "ERROR: Błędna wartość Xg");
                return false;
            }

            if (!float.TryParse(txth.Text, out h))
            {
                errorProvider1.SetError(txth, "ERROR: Błędna wartość h");
                return false;
            }

            if (Xd > Xg)
            {
                errorProvider1.SetError(txtXg, "ERROR: Xd nie może być większe od Xg");
                return false;
            }

            if (h <= 0 || h > (Xg - Xd))
            {
                errorProvider1.SetError(txth, "ERROR: Nieprawidłowa wartość h");
                return false;
            }

            return true;
        }

        void TablicowanieWartościSzeregu(float[,] TWS, float Xd, float Xg, float h)
        {
            // deklaracje pomocnicze
            float X;
            int i;
            for (X = Xd, i = 0; i < TWS.GetLength(0); i++, X += h)
            {
                TWS[i, 0] = X;
                TWS[i, 1] = ObliczenieWartościSzeregu(X);
            }
        }

        float ObliczenieWartościSzeregu(float X)
        {
            float suma = 0;
            float wyraz = X; // pierwszy wyraz
            int znak = 1;

            for (int k = 0; k < 10; k++)
            {
                suma += znak * wyraz;
                // przejście do następnego wyrazu:
                wyraz *= X * X / ((2 * k + 2) * (2 * k + 3));

                znak *= -1;
            }

            return suma;
        }

        private void btnAnimacjaKomputerowa_Click(object sender, EventArgs e)
        {
            // pobranie danych wejściowych
            if (!PobranieDanychWejściowych(out Xd, out Xg, out h))
                return;
            // obliczenie liczby podprzedziałów "h" w przedziale: [Xd, Xg]
            int LiczbaPrzedziałówH = (int)((Xg - Xd) / h + 1);
            // utworzenie egzemplarza tablicy TWS
            TWS = new float[LiczbaPrzedziałówH, 2];
            // stablicowanie wartości szeregu
            TablicowanieWartościSzeregu(TWS, Xd, Xg, h);
            PrzeliczanieWspółrzędnych.UstalWspółrzędne(Xd, Xg, TWS);
            // ustawienie warunków poczetkowych przed rozpoczęciem animacji
            IndexPołozeniaKulki = 0;
            MaxIndexuPołożeniaKulki = TWS.GetLength(0) - 1;
            // uaktywnienie zegara
            timer1.Enabled = true;

            // ustawinie stanu braku aktywności przycisku poleceń
            btnAnimacjaKomputerowa.Enabled = false;

            pbRysownica.Refresh();

        }

        private void btnWizualizacjaTabelarycznaSzeregu_Click(object sender, EventArgs e)
        {
            pictureBox1.Visible = false;
            // ustawienie widoczności DataGridView
            dgvTablicaWartości.Visible = true;
            // pobranie danych wejściowych
            if (!PobranieDanychWejściowych(out Xd, out Xg, out h))
                return;
            // obliczenie liczby podprzedziałów "h" w przedziale: [Xd, Xg]
            int LiczbaPrzedziałówH = (int)((Xg - Xd) / h + 1);
            // utworzenie egzemplarza tablicy TWS
            TWS = new float[LiczbaPrzedziałówH, 2];
            // stablicowanie wartości szeregu
            TablicowanieWartościSzeregu(TWS, Xd, Xg, h);
            // wyczyszczenie tabeli przed wpisaniem nowych danych
            dgvTablicaWartości.Rows.Clear();
            // wpisanie danych do DataGridView
            for (int i = 0; i < TWS.GetLength(0); i++)
            {
                dgvTablicaWartości.Rows.Add(
                    TWS[i, 0], // WartośćZmiennejNiezależnejX
                    TWS[i, 1]  // WartośćSzereguPotęgowegoSx
                );
            }
        }

        private void btnWizualizacjaGraficznaSzeregu_Click(object sender, EventArgs e)
        {
            pictureBox1.Visible = false;
                // ustawienie niewidoczności DataGridView
            dgvTablicaWartości.Visible = false;
            pbRysownica.Visible = true;
            // pobranie danych wejściowych
            if (!PobranieDanychWejściowych(out Xd, out Xg, out h))
                return;
            // obliczenie liczby podprzedziałów "h" w przedziale: [Xd, Xg]
            int LiczbaPrzedziałówH = (int)((Xg - Xd) / h + 1);
            // utworzenie egzemplarza tablicy TWS
            TWS = new float[LiczbaPrzedziałówH, 2];
            // stablicowanie wartości szeregu
            TablicowanieWartościSzeregu(TWS, Xd, Xg, h);
            // ustalenie współrzędnych do odwzorowania
            PrzeliczanieWspółrzędnych.UstalWspółrzędne(Xd, Xg, TWS);
            // wyłączenie animacji
            timer1.Enabled = false;
            // odświeżenie powierzchni graficznej
            pbRysownica.Refresh();

        }

        private void btnResetuj_Click(object sender, EventArgs e)
        {
            // zatrzymanie animacji
            timer1.Enabled = false;
            // wyzerowanie danych
            TWS = null;
            IndexPołozeniaKulki = 0;
            MaxIndexuPołożeniaKulki = 0;
            // ustawienie domyślnego koloru linii toru
            KolorLiniiToru = Color.Red;
            // ustawienie aktywności przycisku animacji
            btnAnimacjaKomputerowa.Enabled = true;
            // odświeżenie powierzchni graficznej
            pbRysownica.Refresh();
            // wyczyszczenie tabeli DataGridView
            dgvTablicaWartości.Rows.Clear();
            // ukrycie DataGridView
            dgvTablicaWartości.Visible = false;
        }

        private void btnZmieńkolorliniitoru_Click(object sender, EventArgs e)
        {
            
            // zmiana koloru linii toru animacji
            using (ColorDialog PaletaKolorów = new ColorDialog())
            {
                PaletaKolorów.Color = KolorLiniiToru;
                if (PaletaKolorów.ShowDialog() == DialogResult.OK)
                {
                    KolorLiniiToru = PaletaKolorów.Color;
                    // odświeżenie powierzchni graficznej
                    pbRysownica.Refresh();
                }
            }
        }

        private void pbRysownica_Paint(object sender, PaintEventArgs e)
        {
            if (TWS == null)
                return;

            if (TWS.GetLength(0) == 0)
                return;

            // pomocznicza deklaracja zmiennej refrecyjnej powierzchni graficznej
            Graphics Rysownica = e.Graphics;
            // oczeszczenie powierzchni graficznej
            Rysownica.Clear(Color.LightCyan);
            // wykreślenie linii układu współrzędnych
            using (Pen PióroXY = new Pen(Color.Black, 2.0F))
            { // skonfigurowanie PióraXY
                PióroXY.DashStyle = DashStyle.Solid;
                // ustawienie "końcówek" kreslonej linii
                PióroXY.StartCap = LineCap.Square;
                PióroXY.EndCap = LineCap.ArrowAnchor;
                // wykreślenie osi Y
                Rysownica.DrawLine(PióroXY,
                    PrzeliczanieWspółrzędnych.WspX(0),
                    PrzeliczanieWspółrzędnych.WspY(PrzeliczanieWspółrzędnych.Ymax),
                    PrzeliczanieWspółrzędnych.WspX(0),
                    PrzeliczanieWspółrzędnych.WspY(PrzeliczanieWspółrzędnych.Ymin));
                // wykreślenie osi X
                Rysownica.DrawLine(PióroXY,
                    PrzeliczanieWspółrzędnych.WspX(PrzeliczanieWspółrzędnych.Xmin),
                    PrzeliczanieWspółrzędnych.WspY(0),
                    PrzeliczanieWspółrzędnych.WspX(PrzeliczanieWspółrzędnych.Xmax),
                    PrzeliczanieWspółrzędnych.WspY(0));
            }
            // wykreslenie opisu osi X oraz osi Y jest na Platonie

            // wykreślenie linii toru
            using (Pen PióroLiniiToru = new Pen(KolorLiniiToru, 1.0F))
            { //skonfigurowanie PióraLinii Toru
                PióroLiniiToru.DashStyle = DashStyle.Dot;
                // ustalen "koncówek" kreslonych odcinków linii prostej
                PióroLiniiToru.StartCap = LineCap.Flat;
                PióroLiniiToru.EndCap = LineCap.Flat;
                for (int j = 0; j < TWS.GetLength(0) - 1; j++)
                    Rysownica.DrawLine(PióroLiniiToru,
                        PrzeliczanieWspółrzędnych.WspX(TWS[j, 0]),
                        PrzeliczanieWspółrzędnych.WspY(TWS[j, 1]),
                        PrzeliczanieWspółrzędnych.WspX(TWS[j + 1, 0]),
                        PrzeliczanieWspółrzędnych.WspY(TWS[j + 1, 1]));
            }

            using (SolidBrush PędzelDlaKulki = new SolidBrush(Color.Yellow))
            {
                int xPix = PrzeliczanieWspółrzędnych.WspX(TWS[IndexPołozeniaKulki, 0]);
                int yPix = PrzeliczanieWspółrzędnych.WspY(TWS[IndexPołozeniaKulki, 1]);

                Rysownica.FillEllipse(PędzelDlaKulki,
                    xPix - PromieńKulki,
                    yPix - PromieńKulki,
                    2 * PromieńKulki, 2 * PromieńKulki);
            }
        }
        public Laboratorium ()
        {
            InitializeComponent();
            // przypisanie adresu referncyjnego utworzonego egzemplarzu formualrza
            UchwytFormularza = this;

            // ustalenie położenia i rozmiatów formularza
            this.Left = Screen.PrimaryScreen.Bounds.Left + Margines;
            this.Top = Screen.PrimaryScreen.Bounds.Top + Margines;
            this.Width = (int)(Screen.PrimaryScreen.Bounds.Width * 0.60F);
            this.Height = (int)(Screen.PrimaryScreen.Bounds.Height * 0.5F);
            this.StartPosition = FormStartPosition.Manual;
            this.AutoScroll = true;

            pbRysownica.Image = new Bitmap(pbRysownica.Width, pbRysownica.Height);
            SzerokoscRysownicy = pbRysownica.Width;
            WysokowscRysownicy = pbRysownica.Height;


        }
    }
}
