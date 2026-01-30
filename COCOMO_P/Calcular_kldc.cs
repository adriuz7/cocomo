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
    public partial class Calcular_kldc : Form
    {
        public Calcular_kldc()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        } 

        private void Btntldc_Click(object sender, EventArgs e)
        {
            double pf, loc, Tld;
            loc = double.Parse(Tlpf.Text);
            pf = double.Parse(Tpf.Text);
            Tld = pf * loc;
            Tldcresult.Text = Tld.ToString();
            Tldc.Text = Tld.ToString();
        }

        private void Btntkldc_Click(object sender, EventArgs e)
        {
            double ld, n, Totalkldc;
            ld = double.Parse(Tldc.Text);            
            n = double.Parse(Lsel.Text);
            Totalkldc = ld/n;
            Tkldc.Text = Totalkldc.ToString(); 
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {            
            Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Dispose();
        }

        private void Btnsig_Click(object sender, EventArgs e)
        {
            Cocomo co = new Cocomo();            
            co.Tkld.Text = Tkldc.Text;
            co.Tkld2.Text = Tkldc.Text;
            co.Tkld3.Text = Tkldc.Text;
            this.Hide();
            co.ShowDialog();            
        }
    }
}
