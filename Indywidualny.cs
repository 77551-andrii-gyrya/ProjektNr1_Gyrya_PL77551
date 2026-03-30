using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
// dodanie nowowej przestreni nazw dla grafiki 2D
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjektNr1_Gyrya_PL77551
{
    public partial class Indywidualny : Form
    {
        
        public const int Margines = 20;
        public int PromieńKulki = 10;

        // deklaracje publiczne dla innych komponentów (Klasy statycznej : PrzeliczenieWspolrzednych)
        public static Indywidualny UchwytFormularza;
        public float Xd, Xg;
        public float[,] TWS;
        static public int SzerokoscRysownicy, WysokowscRysownicy;
        // deklaracje zmiennych identyfikuj acych położenia obiektu animowanego
        int IndexPołozeniaKulki, MaxIndexuPołożeniaKulki;
        float h;
        // dla działania zmiany koloru wykresu
        Color KolorLiniiToru = Color.Red;
        Color KolorLiniiOsi = Color.Black;
        Color KolorKulki = Color.Yellow;
        Color KolorFonu = Color.LightCyan;

        private void timer1_Tick(object sender, EventArgs e)
        {
            // indetyfikacja położenia kulki
            if (IndexPołozeniaKulki >= MaxIndexuPołożeniaKulki)
                IndexPołozeniaKulki = 0;
            else
                IndexPołozeniaKulki++;
            // odświeżenie powierzchni
            agpbRysownica.Refresh();
        }

        bool PobranieDanychWejściowych(out float agXd, out float agXg, out float agh)
        { // na potrzeby szybkiego  uruchomienia animacji przyjmujemy
            agXd = 0; agXg = 0; agh = 0;
            errorProvider1.Clear();

            if (!float.TryParse(agtxtXd.Text, out agXd))
            {
                errorProvider1.SetError(agtxtXd, "ERROR: Błędna wartość Xd");
                return false;
            }

            if (!float.TryParse(agtxtXg.Text, out agXg))
            {
                errorProvider1.SetError(agtxtXg, "ERROR: Błędna wartość Xg");
                return false;
            }

            if (!float.TryParse(agtxth.Text, out agh))
            {
                errorProvider1.SetError(agtxth, "ERROR: Błędna wartość h");
                return false;
            }

            if (agXd > agXg)
            {
                errorProvider1.SetError(agtxtXg, "ERROR: Xd nie może być większe od Xg");
                return false;
            }

            if (agh <= 0 || agh > (agXg - agXd))
            {
                errorProvider1.SetError(agtxth, "ERROR: Nieprawidłowa wartość h");
                return false;
            }

            return true;
        }

        void TablicowanieWartościSzeregu(float[,] agTWS, float agXd, float agXg, float agh)
        {
            // deklaracje pomocnicze
            float agX;
            int agi;
            for (agX = agXd, agi = 0; agi < TWS.GetLength(0); agi++, agX += agh)
            {
                TWS[agi, 0] = (float)Math.Round(agX, 2);
                TWS[agi, 1] = (float)Math.Round(ObliczenieWartościSzeregu(agX), 2);
            }
        }

        float ObliczenieWartościSzeregu(float agX)
        {
            float agsuma = 0;
            for (int agk = 1; agk < 10; agk++)
            {
                agsuma += (float)(Math.Pow(agX, agk)) / agk;
            }
            return agsuma;
        }

        private void btnWizualizacjaTabelarycznaSzeregu_Click(object sender, EventArgs e)
        {
            pictureBox1.Visible = false;
            // ustawienie widoczności DataGridView
            agdgvTablicaWartości.Visible = true;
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
            agdgvTablicaWartości.Rows.Clear();
            // wpisanie danych do DataGridView
            for (int agi = 0; agi < TWS.GetLength(0); agi++)
            {
                agdgvTablicaWartości.Rows.Add(
                    TWS[agi, 0], // WartośćZmiennejNiezależnejX
                    TWS[agi, 1]  // WartośćSzereguPotęgowegoSx
                );
            }
        }

        private void agbtnWizualizacjaGraficznaSzeregu_Click(object sender, EventArgs e)
        {
            pictureBox1.Visible = false;
            // ustawienie niewidoczności DataGridView
            agdgvTablicaWartości.Visible = false;
            agpbRysownica.Visible = true;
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
            PrzeliczanieWspółrzędnychInd.UstalWspółrzędne(Xd, Xg, TWS);
            // wyłączenie animacji
            timer1.Enabled = false;
            // odświeżenie powierzchni graficznej
            agpbRysownica.Refresh();
        }

        private void agpbRysownica_Paint(object sender, PaintEventArgs e)
        {

            if (TWS == null)
                return;

            if (TWS.GetLength(0) == 0)
                return;

            // pomocznicza deklaracja zmiennej refrecyjnej powierzchni graficznej
            Graphics agRysownica = e.Graphics;
            // oczeszczenie powierzchni graficznej
            agRysownica.Clear(KolorFonu);
            // wykreślenie linii układu współrzędnych
            using (Pen agPióroXY = new Pen(KolorLiniiOsi, 2.0F))
            { // skonfigurowanie PióraXY
                agPióroXY.DashStyle = DashStyle.Solid;
                // ustawienie "końcówek" kreslonej linii
                agPióroXY.StartCap = LineCap.Square;
                agPióroXY.EndCap = LineCap.ArrowAnchor;
                // wykreślenie osi Y
                agRysownica.DrawLine(agPióroXY,
                    PrzeliczanieWspółrzędnychInd.WspX(0),
                    PrzeliczanieWspółrzędnychInd.WspY(PrzeliczanieWspółrzędnychInd.Ymax),
                    PrzeliczanieWspółrzędnychInd.WspX(0),
                    PrzeliczanieWspółrzędnychInd.WspY(PrzeliczanieWspółrzędnychInd.Ymin));
                // wykreślenie osi X
                agRysownica.DrawLine(agPióroXY,
                    PrzeliczanieWspółrzędnychInd.WspX(PrzeliczanieWspółrzędnychInd.Xmin),
                    PrzeliczanieWspółrzędnychInd.WspY(0),
                    PrzeliczanieWspółrzędnychInd.WspX(PrzeliczanieWspółrzędnychInd.Xmax),
                    PrzeliczanieWspółrzędnychInd.WspY(0));
            }
            // wykreslenie opisu osi X oraz osi Y 
                using (Font CzcionkaOpisuOsi = new Font("Arial", 10, FontStyle.Bold))
                {
                    // opis osi X
                    agRysownica.DrawString("X", CzcionkaOpisuOsi, Brushes.Black,
                        PrzeliczanieWspółrzędnychInd.WspX(PrzeliczanieWspółrzędnychInd.Xmax) - 20,
                        PrzeliczanieWspółrzędnychInd.WspY(0) + 5);
                    // opis osi Y
                    agRysownica.DrawString("Sx", CzcionkaOpisuOsi, Brushes.Black,
                        PrzeliczanieWspółrzędnychInd.WspX(0) + 5,
                        PrzeliczanieWspółrzędnychInd.WspY(PrzeliczanieWspółrzędnychInd.Ymax) + 5);
            }


            // wykreślenie linii toru
            using (Pen agPióroLiniiToru = new Pen(KolorLiniiToru, 1.0F))
            { //skonfigurowanie PióraLinii Toru
                agPióroLiniiToru.DashStyle = DashStyle.Dot;
                // ustalen "koncówek" kreslonych odcinków linii prostej
                agPióroLiniiToru.StartCap = LineCap.Flat;
                agPióroLiniiToru.EndCap = LineCap.Flat;
                for (int j = 0; j < TWS.GetLength(0) - 1; j++)
                    agRysownica.DrawLine(agPióroLiniiToru,
                        PrzeliczanieWspółrzędnychInd.WspX(TWS[j, 0]),
                        PrzeliczanieWspółrzędnychInd.WspY(TWS[j, 1]),
                        PrzeliczanieWspółrzędnychInd.WspX(TWS[j + 1, 0]),
                        PrzeliczanieWspółrzędnychInd.WspY(TWS[j + 1, 1]));
            }

            using (SolidBrush agPędzelDlaKulki = new SolidBrush(KolorKulki))
            {
                int agxPix = PrzeliczanieWspółrzędnychInd.WspX(TWS[IndexPołozeniaKulki, 0]);
                int agyPix = PrzeliczanieWspółrzędnychInd.WspY(TWS[IndexPołozeniaKulki, 1]);

                agRysownica.FillEllipse(agPędzelDlaKulki,
                    agxPix - PromieńKulki,
                    agyPix - PromieńKulki,
                    2 * PromieńKulki, 2 * PromieńKulki);
            }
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
            PrzeliczanieWspółrzędnychInd.UstalWspółrzędne(Xd, Xg, TWS);
            // ustawienie warunków poczetkowych przed rozpoczęciem animacji
            IndexPołozeniaKulki = 0;
            MaxIndexuPołożeniaKulki = TWS.GetLength(0) - 1;
            // uaktywnienie zegara
            timer1.Enabled = true;

            // ustawinie stanu braku aktywności przycisku poleceń
            agbtnAnimacjaKomputerowa.Enabled = false;

            agpbRysownica.Refresh();
        }

        private void timer1_Tick_1(object sender, EventArgs e)
        {
            // indetyfikacja położenia kulki
            if (IndexPołozeniaKulki >= MaxIndexuPołożeniaKulki)
                IndexPołozeniaKulki = 0;
            else
                IndexPołozeniaKulki++;
            // odświeżenie powierzchni
            agpbRysownica.Refresh();
        }

        private void grubośćLiniiToolStripMenuItem_Click(object sender, EventArgs e)
        {
                using (Form agGrubośćLiniiForm = new Form())
                {
                    agGrubośćLiniiForm.Text = "Ustawienie grubości linii toru animacji";
                    agGrubośćLiniiForm.Size = new Size(300, 150);
                    agGrubośćLiniiForm.StartPosition = FormStartPosition.CenterParent;
    
                    NumericUpDown agnudGrubośćLinii = new NumericUpDown();
                    agnudGrubośćLinii.Minimum = 1;
                    agnudGrubośćLinii.Maximum = 10;
                    agnudGrubośćLinii.Value = 1;
                    agnudGrubośćLinii.Location = new Point(20, 20);
                    agGrubośćLiniiForm.Controls.Add(agnudGrubośćLinii);
    
                    Button agbtnOK = new Button();
                    agbtnOK.Text = "OK";
                    agbtnOK.Location = new Point(20, 60);
                    agbtnOK.Click += (s, args) =>
                    {
                        // Zmiana grubości linii toru animacji
                        using (Pen agPióroLiniiToru = new Pen(KolorLiniiToru, (float)agnudGrubośćLinii.Value))
                        {
                            agPióroLiniiToru.DashStyle = DashStyle.Dot;
                            agPióroLiniiToru.StartCap = LineCap.Flat;
                            agPióroLiniiToru.EndCap = LineCap.Flat;
                            for (int j = 0; j < TWS.GetLength(0) - 1; j++)
                                agpbRysownica.CreateGraphics().DrawLine(agPióroLiniiToru,
                                    PrzeliczanieWspółrzędnychInd.WspX(TWS[j, 0]),
                                    PrzeliczanieWspółrzędnychInd.WspY(TWS[j, 1]),
                                    PrzeliczanieWspółrzędnychInd.WspX(TWS[j + 1, 0]),
                                    PrzeliczanieWspółrzędnychInd.WspY(TWS[j + 1, 1]));
                        }
                        agGrubośćLiniiForm.Close();
                    };
                    agGrubośćLiniiForm.Controls.Add(agbtnOK);
    
                    agGrubośćLiniiForm.ShowDialog();
            }

        }

        private void zapiszBitmapęToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog agOknoWyboryPlikuDoZapisu = new SaveFileDialog();
            agOknoWyboryPlikuDoZapisu.Title = "Zapisanie wykresu do pliku graficznego";
            agOknoWyboryPlikuDoZapisu.Filter = "PNG Files(*.png)|*.png| all files(*.*) | *.*";
            agOknoWyboryPlikuDoZapisu.FilterIndex = 1;
            agOknoWyboryPlikuDoZapisu.InitialDirectory = "G:\\";
            agOknoWyboryPlikuDoZapisu.RestoreDirectory = true;
            if (agOknoWyboryPlikuDoZapisu.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    agpbRysownica.Image.Save(agOknoWyboryPlikuDoZapisu.FileName, System.Drawing.Imaging.ImageFormat.Png);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("ERROR: zapisanie wykresu do pliku graficznego nie powidło się z przyczyn technicznych --> " + ex.Message, "ERROR", MessageBoxButtons.OK);
                }
            }
            agOknoWyboryPlikuDoZapisu.Dispose();

        }

        private void kulkiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (ColorDialog agPaletaKolorów = new ColorDialog())
            {
                agPaletaKolorów.Color = KolorKulki; // domyślny kolor kulki
                if (agPaletaKolorów.ShowDialog() == DialogResult.OK)
                {
                    // zmiana koloru kulki
                    KolorKulki = agPaletaKolorów.Color;
                    // odświeżenie powierzchni graficznej
                    agpbRysownica.Refresh();
                }
            }
        }
        private void liniiToruanimacjiToolStripMenuItem_Click(object sender, EventArgs e)
        {

            // zmiana koloru linii toru animacji
            using (ColorDialog agPaletaKolorów = new ColorDialog())
            {
                agPaletaKolorów.Color = KolorLiniiToru;
                if (agPaletaKolorów.ShowDialog() == DialogResult.OK)
                {
                    KolorLiniiToru = agPaletaKolorów.Color;
                    // odświeżenie powierzchni graficznej
                    agpbRysownica.Refresh();
                }
            }
        }

        private void osiKoordynatówToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (ColorDialog agPaletaKolorów = new ColorDialog())
            {
                agPaletaKolorów.Color = KolorLiniiOsi; // domyślny kolor osi
                if (agPaletaKolorów.ShowDialog() == DialogResult.OK)
                {
                    // zmiana koloru osi układu współrzędnych
                    KolorLiniiOsi = agPaletaKolorów.Color;
                    // odświeżenie powierzchni graficznej
                    agpbRysownica.Refresh();
                }
            }
        }

        private void stylLiniiToruAnimacjiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (Form agStylLiniiForm = new Form())
            {
                agStylLiniiForm.Text = "Ustawienie stylu linii toru animacji";
                agStylLiniiForm.Size = new Size(300, 150);
                agStylLiniiForm.StartPosition = FormStartPosition.CenterParent;
                ComboBox agcbStylLinii = new ComboBox();
                agcbStylLinii.Items.AddRange(Enum.GetNames(typeof(DashStyle)));
                agcbStylLinii.SelectedIndex = 1; // Domyślnie ustawiony na DashStyle.Dot
                agcbStylLinii.Location = new Point(20, 20);
                agStylLiniiForm.Controls.Add(agcbStylLinii);
                Button agbtnOK = new Button();
                agbtnOK.Text = "OK";
                agbtnOK.Location = new Point(20, 60);
                agbtnOK.Click += (s, args) =>
                {
                    // Zmiana stylu linii toru animacji
                    using (Pen agPióroLiniiToru = new Pen(KolorLiniiToru, 1.0F))
                    {
                        agPióroLiniiToru.DashStyle = (DashStyle)Enum.Parse(typeof(DashStyle), agcbStylLinii.SelectedItem.ToString());
                        agPióroLiniiToru.StartCap = LineCap.Flat;
                        agPióroLiniiToru.EndCap = LineCap.Flat;
                        for (int j = 0; j < TWS.GetLength(0) - 1; j++)
                            agpbRysownica.CreateGraphics().DrawLine(agPióroLiniiToru,
                                PrzeliczanieWspółrzędnychInd.WspX(TWS[j, 0]),
                                PrzeliczanieWspółrzędnychInd.WspY(TWS[j, 1]),
                                PrzeliczanieWspółrzędnychInd.WspX(TWS[j + 1, 0]),
                                PrzeliczanieWspółrzędnychInd.WspY(TWS[j + 1, 1]));
                    }
                    agStylLiniiForm.Close();
                };
                agStylLiniiForm.Controls.Add(agbtnOK);
                agStylLiniiForm.ShowDialog();
            }

        }

        private void fonuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (ColorDialog agPaletaKolorów = new ColorDialog())
            {
                agPaletaKolorów.Color = KolorFonu; // domyślny kolor tła
                if (agPaletaKolorów.ShowDialog() == DialogResult.OK)
                {
                    // zmiana koloru tła powierzchni graficznej
                    KolorFonu = agPaletaKolorów.Color;
                    // odświeżenie powierzchni graficznej
                    agpbRysownica.Refresh();
                }
            }
        }

        private void Indywidualny_FormClosing(object sender, FormClosingEventArgs e)
        {
            // zapytanie użytkownika o potwierdzenie zamknięcia formularza i przejście do Kokpitu
            DialogResult agresult = MessageBox.Show("Czy na pewno chcesz zamknąć ten formularz i przejść do Kokpitu?", "Potwierdzenie", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (agresult == DialogResult.Yes)
            {
                // ukrycie tego formularza
                this.Hide();
                // pokazanie Kokpitu
                foreach (Form RefForm in Application.OpenForms)
                {
                    if (RefForm is Kokpit)
                    {
                        RefForm.Show();
                        return;
                    }
                }
                // Jeśli Kokpit nie jest otwarty → utwórz nowy formularz Kokpit
                Kokpit kokpit = new Kokpit();
                kokpit.Show();
            }
            else
            {
                // anulowanie zamknięcia formularza
                e.Cancel = true;
            }

        }

        private void zapiszDaneZTabeliDataGridViewToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!agdgvTablicaWartości.Visible)
            {
                // kontrolka DataGridView nie jest odsłonięta
                errorProvider1.SetError(agbtnWizualizacjaTabelarycznaSzeregu, "ERROR: operacja nie może byc zrealizowana, gdyż dgvTablicaWartości nie jest odsłonięta");
                return; // przerwanie dalszej obsługi zdarzenia Click
            }
            SaveFileDialog agOknoWyboryPlikuDoZapisu = new SaveFileDialog();
            agOknoWyboryPlikuDoZapisu.Title = "Zapisanie danych z tabeli DataGridView do pliku tekstowego";
            agOknoWyboryPlikuDoZapisu.Filter = "Text Files(*.txt)|*.txt| all files(*.*) | *.*";
            agOknoWyboryPlikuDoZapisu.FilterIndex = 1;
            agOknoWyboryPlikuDoZapisu.InitialDirectory = "G:\\";
            agOknoWyboryPlikuDoZapisu.RestoreDirectory = true;
            if (agOknoWyboryPlikuDoZapisu.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (StreamWriter agPlikTekstowy = new StreamWriter(agOknoWyboryPlikuDoZapisu.FileName))
                    {
                        for (int i = 0; i < agdgvTablicaWartości.Rows.Count - 1; i++)
                        {
                            string XValue = agdgvTablicaWartości.Rows[i].Cells[0].Value?.ToString() ?? "";
                            string SxValue = agdgvTablicaWartości.Rows[i].Cells[1].Value?.ToString() ?? "";
                            agPlikTekstowy.WriteLine($"{XValue}\t{SxValue}");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("ERROR: zapisanie danych z tabeli DataGridView nie powidło się z przyczyn technicznych --> " + ex.Message, "ERROR", MessageBoxButtons.OK);
                }
            }
            agOknoWyboryPlikuDoZapisu.Dispose();

        }

        private void przedToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //prędkość animacji jest odwrotnie proporcjonalna do wartości "h" (im mniejsza wartość "h", tym większa prędkość animacji)
            if (h <= 0)
            {
                errorProvider1.SetError(agtxth, "ERROR: Nieprawidłowa wartość h");
                return;
            }
            timer1.Interval = (int)(1000 / (1 /h)); // Przykładowa formuła do obliczenia interwału na podstawie "h"


        }

        private void plikToolStripMenuItem_Click(object sender, EventArgs e)
        {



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
            agbtnAnimacjaKomputerowa.Enabled = true;
            // odświeżenie powierzchni graficznej
            agpbRysownica.Refresh();
            // wyczyszczenie tabeli DataGridView
            agdgvTablicaWartości.Rows.Clear();
            // ukrycie DataGridView
            agdgvTablicaWartości.Visible = false;
        }

        private void btnZmieńkolorliniitoru_Click(object sender, EventArgs e)
        {

            // zmiana koloru linii toru animacji
            using (ColorDialog agPaletaKolorów = new ColorDialog())
            {
                agPaletaKolorów.Color = KolorLiniiToru;
                if (agPaletaKolorów.ShowDialog() == DialogResult.OK)
                {
                    KolorLiniiToru = agPaletaKolorów.Color;
                    // odświeżenie powierzchni graficznej
                    agpbRysownica.Refresh();
                }
            }
        }
        
        public Indywidualny()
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

            agpbRysownica.Image = new Bitmap(agpbRysownica.Width, agpbRysownica.Height);
            SzerokoscRysownicy = agpbRysownica.Width;
            WysokowscRysownicy = agpbRysownica.Height;
        }
    }
}
