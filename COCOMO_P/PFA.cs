using System;
using System.Windows.Forms;

namespace COCOMO
{
    public partial class PFA : Form
    {
        public PFA()
        {
            InitializeComponent();
        }

        public int FA(int[] fa)
        {
            int s = 0;

            for (int i = 0; i < 14; i++)
            {
                s = s + fa[i];
            }
            return s;
        }
        private void btnFA_Click(object sender, EventArgs e)
        {
            int[] fa = new int[14];
            int s;
            fa[0] = int.Parse(t1.Text); fa[1] = int.Parse(t2.Text); fa[2] = int.Parse(t3.Text);
            fa[3] = int.Parse(t4.Text); fa[4] = int.Parse(t5.Text); fa[5] = int.Parse(t6.Text);
            fa[6] = int.Parse(t7.Text); fa[7] = int.Parse(t8.Text); fa[8] = int.Parse(t9.Text);
            fa[9] = int.Parse(t10.Text); fa[10] = int.Parse(t11.Text); fa[11] = int.Parse(t12.Text);
            fa[12] = int.Parse(t13.Text); fa[13] = int.Parse(t14.Text);
            s = FA(fa);
            tt.Text = s.ToString();
            tp3.Text = s.ToString();
        }
        private void btnTPFA_Click(object sender, EventArgs e)
        {
            double pf, n1, n2, n3, re;
            pf = Convert.ToDouble(tpfsa.Text); n1 = Convert.ToDouble(tp1.Text); n2 = Convert.ToDouble(tp2.Text);
            n3 = Convert.ToDouble(tp3.Text);
            re = (pf) * (n1 + n2 * n3);
            total.Text = re.ToString();
        }
    
        private void PFA_Load(object sender, EventArgs e)
        {

            MessageBox.Show("PASOS PARA CALCULAR FACTOR DE AJUSTE \n ------------------------------------ \n 1.- Llenar Puntuaciones del 0 a 5 \n" +
                " 2.- Presiona  TOTAL FA \n 3.- Presiona TOTAL PFA \n 4.- Presione Siguiente");

        }
        private void button4_Click(object sender, EventArgs e)
        {
            Dispose();
        }
        private void Limpiar()
        {
            t1.Text = "0"; t2.Text = "0"; t3.Text = "0";
            t4.Text = "0"; t5.Text = "0"; t6.Text = "0";
            t8.Text = "0"; t9.Text = "0"; t7.Text = "0";
            t10.Text = "0"; t11.Text = "0"; t12.Text = "0";
            t13.Text = "0"; t14.Text = "0"; tp3.Text = "0";
            tt.Text = " "; total.Text = " ";
            t1.Focus();
        }        
        private void Btnlimpiar_Click_2(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void btnSig_Click(object sender, EventArgs e)
        {
            Loc pfa = new Loc();
            pfa.Resultadopfa.Text = total.Text;
            this.Hide();
            pfa.Show();
        }
    }
}
