using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace COCOMO
{
    public partial class Cocomo : Form
    {
        public Cocomo()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }
        // COCOMO ORGANICO
        private void Btne1_Click(object sender, EventArgs e)
        {
            double a, b, kl, E, es;
            a = double.Parse(la1.Text); b = double.Parse(lb1.Text);
            kl = double.Parse(Tkld.Text);
            E = a * (Math.Pow(kl, b));
            es = Math.Round(E, 3);            
            Tesf.Text = es.ToString();
            tesf2.Text = es.ToString();
            tesf3.Text = es.ToString();
        }

        private void Btnt1_Click(object sender, EventArgs e)
        {
            double a, b, kl, T;
            a = double.Parse(lc1.Text); b = double.Parse(ld1.Text);
            kl = double.Parse(Tesf.Text);
            T = a * (Math.Pow(kl, b));
            int ts = Convert.ToInt32(T);
            Tt1.Text = ts.ToString();
            tt2.Text = ts.ToString();
        }

        private void Btnp1_Click(object sender, EventArgs e)
        {
            double E, T, P;
            E = double.Parse(tesf3.Text); T = double.Parse(tt2.Text);
            P = E/T;
            int ps = Convert.ToInt32(P);
            tper1.Text = ps.ToString();
        }
        // COCOMO SEMI - ACOPLADO
        private void Btne2_Click(object sender, EventArgs e)
        {
            double a, b, kl, E, es;
            a = double.Parse(la2.Text); b = double.Parse(lb2.Text);
            kl = double.Parse(Tkld2.Text);
            E = a * (Math.Pow(kl, b));
            es = Math.Round(E, 3);
            te2.Text = es.ToString();
            te3.Text = es.ToString();
            te4.Text = es.ToString();
        }

        private void Btnt2_Click(object sender, EventArgs e)
        {
            double a, b, kl, T;
            a = double.Parse(lc2.Text); b = double.Parse(ld2.Text);
            kl = double.Parse(te3.Text);
            T = a * (Math.Pow(kl, b));
            int ts = Convert.ToInt32(T);
            tiem1.Text = ts.ToString();
            tiem2.Text = ts.ToString();
        }

        private void btnp2_Click(object sender, EventArgs e)
        {
            double E, T, P;
            E = double.Parse(te4.Text); T = double.Parse(tiem2.Text);
            P = E/T;
            int ps = Convert.ToInt32(P);
            tper2.Text = ps.ToString();
        }
        // COCOMO EMPOTRADO
        private void Btne3_Click(object sender, EventArgs e)
        {
            double a, b, kl, E, es;
            a = double.Parse(la3.Text); b = double.Parse(lb3.Text);
            kl = double.Parse(Tkld3.Text);
            E = a * (Math.Pow(kl, b));
            es = Math.Round(E, 3);
            tee1.Text = es.ToString();
            tee2.Text = es.ToString();
            tee3.Text = es.ToString();
        }

        private void Btnt3_Click(object sender, EventArgs e)
        {
            double a, b, kl, T;
            a = double.Parse(lc3.Text); b = double.Parse(ld3.Text);
            kl = double.Parse(tee2.Text);
            T = a * (Math.Pow(kl, b));
            int ts = Convert.ToInt32(T);
            ttp1.Text = ts.ToString();
            ttp2.Text = ts.ToString();
        }

        private void Btnp3_Click(object sender, EventArgs e)
        {
            double E, T, P;
            E = double.Parse(tee2.Text); T = double.Parse(ttp2.Text);
            P = E / T;
            int ps = Convert.ToInt32(P);
            tper3.Text = ps.ToString();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Close();
        }
        // para mandar resultados de organico a costo
        private void button1_Click(object sender, EventArgs e)
        {
            Costo costo = new Costo();
            costo.tsper.Text = tper1.Text;
            costo.lc1.Text = Tt1.Text;
            costo.lc2.Text = tper1.Text;
            this.Hide();
            costo.ShowDialog();
        }
        // para mandar resultados de semi - acoplado a costo
        private void Btnsalsemi_Click(object sender, EventArgs e)
        {
            Costo costo = new Costo();
            costo.tsper.Text = tper2.Text;
            costo.lc1.Text = tiem1.Text;
            costo.lc2.Text = tper2.Text;

            this.Hide();
            costo.ShowDialog();
        }
        // para mandar resultados de empotrado a costo
        private void Btnsalemp_Click(object sender, EventArgs e)
        {
            Costo costo = new Costo();
            costo.tsper.Text = tper3.Text;
            costo.lc1.Text = tee1.Text;
            costo.lc2.Text= tper3.Text;
            this.Hide();
            costo.ShowDialog();
        }
    }
}
