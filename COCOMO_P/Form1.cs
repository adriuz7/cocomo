using System;
using System.Windows.Forms;

namespace COCOMO
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        public int Total(int ent1, int ent2, int ent3, int pe, int pe2, int pe3)
        {
            int r1, r2, r3, rt;

            r1 = ent1 * pe;
            r2 = ent2 * pe2;
            r3 = ent3 * pe3;
            rt = r1 + r2 + r3;

            return rt;
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            MessageBox.Show("PASOS PARA CALCULAR PFSA \n ------------------------------------ \n 1.- Llenar CANTIDADES \n" +
                " 2.- Presiona  TOTAL \n 3.- Presiona TOTAL PFSA \n 4.- Presione Siguiente");
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Dispose();
        }

        private void btnTotal_Click(object sender, EventArgs e)
        {
            int pe, pe2, pe3, ent1, ent2, ent3, rt;
            pe = int.Parse(tpen1.Text); pe2 = int.Parse(tpen2.Text); pe3 = int.Parse(tpen3.Text);
            ent1 = int.Parse(tent1.Text); ent2 = int.Parse(tent2.Text); ent3 = int.Parse(tent3.Text);
            rt = Total(pe, pe2, pe3, ent1, ent2, ent3);
            t1.Text = rt.ToString();

            pe = int.Parse(tps1.Text); pe2 = int.Parse(tps2.Text); pe3 = int.Parse(tps3.Text);
            ent1 = int.Parse(ts1.Text); ent2 = int.Parse(ts2.Text); ent3 = int.Parse(ts3.Text);
            rt = Total(pe, pe2, pe3, ent1, ent2, ent3);
            t2.Text = rt.ToString();

            pe = int.Parse(tpc1.Text); pe2 = int.Parse(tpc2.Text); pe3 = int.Parse(tpc3.Text);
            ent1 = int.Parse(tc1.Text); ent2 = int.Parse(tc2.Text); ent3 = int.Parse(tc3.Text);
            rt = Total(pe, pe2, pe3, ent1, ent2, ent3);
            t3.Text = rt.ToString();

            pe = int.Parse(tpl1.Text); pe2 = int.Parse(tpl2.Text); pe3 = int.Parse(tpl3.Text);
            ent1 = int.Parse(tl1.Text); ent2 = int.Parse(tl2.Text); ent3 = int.Parse(tl3.Text);
            rt = Total(pe, pe2, pe3, ent1, ent2, ent3);
            t4.Text = rt.ToString();

            pe = int.Parse(tpi1.Text); pe2 = int.Parse(tpi2.Text); pe3 = int.Parse(tpi3.Text);
            ent1 = int.Parse(ti1.Text); ent2 = int.Parse(ti2.Text); ent3 = int.Parse(ti3.Text);
            rt = Total(pe, pe2, pe3, ent1, ent2, ent3);
            t5.Text = rt.ToString();
        }

        private void btnTotPFSA_Click(object sender, EventArgs e)
        {
            int total, tt1, tt2, tt3, tt4, tt5;
            tt1 = int.Parse(t1.Text); tt2 = int.Parse(t2.Text); tt3 = int.Parse(t3.Text);
            tt4 = int.Parse(t4.Text); tt5 = int.Parse(t5.Text);
            total = tt1 + tt2 + tt3 + tt4 + tt5;
            tt.Text = total.ToString();
            if (total < 100)
            {
                MessageBox.Show("Error");
            }
        }
        private void limpiar()
        {
            tent1.Text = " "; tent2.Text = " "; tent3.Text = " ";
            ts1.Text = " "; ts2.Text = " "; ts3.Text = " ";
            tc1.Text = " "; tc2.Text = " "; tc3.Text = " ";
            tl1.Text = " "; tl2.Text = " "; tl3.Text = " ";
            ti1.Text = " "; ti2.Text = " "; ti3.Text = " ";
            t1.Text = " "; t2.Text = " "; t3.Text = " ";
            t4.Text = " "; t5.Text = " "; tt.Text = " ";
            tent1.Focus();
        }
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            limpiar();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            PFA pf = new PFA();
            pf.tpfsa.Text = tt.Text;
            this.Hide();
            pf.Show();
        }
    }
}
