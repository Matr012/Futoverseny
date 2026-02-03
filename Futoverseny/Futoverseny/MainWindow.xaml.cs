using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace Futoverseny
{
    public partial class MainWindow : Window
    {
        List<Futo> futok;

        public MainWindow()
        {
            InitializeComponent();
            futok = new List<Futo>();
        }

        private void Megnyit_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Szöveges fájl (*.txt)|*.txt";

            if (ofd.ShowDialog() == true)
            {
                futok.Clear();
                lbFutok.Items.Clear();

                StreamReader sr = new StreamReader(ofd.FileName);
                string sor;

                while ((sor = sr.ReadLine()) != null)
                {
                    string[] adatok = sor.Split(';');

                    Futo f = new Futo();
                    f.Rajtszam = int.Parse(adatok[0]);
                    f.Nev = adatok[1];
                    f.SzuletesiDatum = DateTime.Parse(adatok[2]);
                    f.Orszag = adatok[3];

                    
                    string ido = adatok[4];           
                    string[] percMasodperc = ido.Split(':');
                    string[] masodpercSzazad = percMasodperc[1].Split('.');

                    int perc = int.Parse(percMasodperc[0]);
                    int masodperc = int.Parse(masodpercSzazad[0]);
                    int szazad = int.Parse(masodpercSzazad[1]);

                    f.Idoeredmeny = new TimeSpan(0, 0, perc, masodperc, szazad * 10);
                    

                    futok.Add(f);
                    lbFutok.Items.Add(f.Nev);
                }

                sr.Close();
            }
        }

        private void lbFutok_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lbFutok.SelectedIndex >= 0)
            {
                Futo f = futok[lbFutok.SelectedIndex];

                tbRajtszam.Text = f.Rajtszam.ToString();
                tbOrszag.Text = f.Orszag;
                tbIdo.Text = f.Idoeredmeny.ToString();

                int eletkor = DateTime.Now.Year - f.SzuletesiDatum.Year;
                tbEletkor.Text = eletkor.ToString();
            }
        }

        private void Eredmenylista_Click(object sender, RoutedEventArgs e)
        {
            EredmenyLista ablak = new EredmenyLista(futok);
            ablak.ShowDialog();
        }
    }
}
