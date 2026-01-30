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
    public partial class Costo : Form
    {
        public Costo()
        {
            InitializeComponent();
        }
        public void llena_ver(int[] v, int n)
        {
            for (int i = 0; i < n; i++)
            {
                v[i] = int.Parse(Microsoft.VisualBasic.Interaction.InputBox("Ingrese un número del vector"));
                Sueldo.Items.Add(v[i]);

            }
        }        
        public void mostrar_ver(int[] v, int n, ref string re)
        {

            for (int i = 0; i < n; i++)
            {
                re = re + v[i].ToString() + " Bs.";
            }
            
        }
        public int Media_vec(int[] V, int n)
        {
            int i, s = 0, r=0;

            for (i = 0; i < n; i++)
            {
                s = s + V[i];             
            }
            r = s / n;
            return r;

        }
        private void Btnsp_Click(object sender, EventArgs e)
        {
            Sueldo.Items.Clear();
            int nu, n, s=0;
           
            n = int.Parse(tsper.Text);
            int [] a = new int[n];
            a[0] = n;
            for (int i = 1; i <= a.Length; i++)
            {
                nu = int.Parse(Microsoft.VisualBasic.Interaction.InputBox("Ingrese el sueldo de los programadores"));
                Sueldo.Items.Add(nu + " Bs.");
                s = s + nu;
            }
            double suma = Convert.ToDouble(s);
            double v = Convert.ToDouble(a.Length);
            double r = 0.0, sueldo;
            r = suma / v;
            sueldo = Math.Round(r, 2);
            tsp.Text = r.ToString();
            lc3.Text = r.ToString();
        }

        private void Btncs_Click(object sender, EventArgs e)
        {
            double t, p, s, cdb, cdd, b, d;
            t= Convert.ToDouble(lc1.Text); p= Convert.ToDouble(lc2.Text); s= Convert.ToDouble(lc3.Text);
            cdb = t * p * s;
            cdd= cdb / 6.94;
            b= Math.Round(cdb, 2);
            d= Math.Round(cdd, 2);
            tcdb.Text = b.ToString();
            tcdd.Text = d.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Sueldo_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
