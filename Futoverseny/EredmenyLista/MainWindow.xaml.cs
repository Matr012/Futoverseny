using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Windows;

namespace Futoverseny
{
    public partial class EredmenyLista : Window
    {
        List<Futo> rendezett;

        public EredmenyLista(List<Futo> futok)
        {
            InitializeComponent();

            rendezett = new List<Futo>(futok);
            rendezett.Sort(new IdoComparer());

            foreach (Futo f in rendezett)
            {
                lbEredmenyek.Items.Add(f.Nev + " - " + f.Idoeredmeny);
            }
        }

        private void lbEredmenyek_MouseRightButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            StreamWriter sw = new StreamWriter("EREDMENYEK.txt");

            foreach (Futo f in rendezett)
            {
                sw.WriteLine(f.Nev + ";" + f.Idoeredmeny);
            }

            sw.Close();

            MessageBox.Show("Eredmények elmentve.");
        }
    }
}
