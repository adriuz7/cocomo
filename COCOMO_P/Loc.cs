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
    public partial class Loc : Form
    {
        public Loc()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Btnasm_Click(object sender, EventArgs e)
        {
            int n = 320;
            Tloc.Text = n.ToString();
            Lsel.Text = "SU SELECCION ES: ASSEMBLER";
        }

        private void Btnc_Click(object sender, EventArgs e)
        {
            int n = 107;
            Tloc.Text = n.ToString();
            Lsel.Text = "        SU SELECCION ES: C";
        }

        private void Btnalgol_Click(object sender, EventArgs e)
        {
            int n = 105;
            Tloc.Text = n.ToString();
            Lsel.Text = "    SU SELECCION ES: ALGOL";
        }

        private void Btnfortran_Click(object sender, EventArgs e)
        {
            int n = 105;
            Tloc.Text = n.ToString();
            Lsel.Text = "   SU SELECCION ES: FORTRAN";
        }

        private void Btnpasacal_Click(object sender, EventArgs e)
        {
            int n = 91;
            Tloc.Text = n.ToString();
            Lsel.Text = "    SU SELECCION ES: PASCAL";
        }

        private void Btnrpg_Click(object sender, EventArgs e)
        {
            int n = 80;
            Tloc.Text = n.ToString();
            Lsel.Text = "       SU SELECCION ES: RPG";
        }

        private void Btnpl_Click(object sender, EventArgs e)
        {
            int n = 59;
            Tloc.Text = n.ToString();
            Lsel.Text = "       SU SELECCION ES: C #";
        }

        private void Btnmodula_Click(object sender, EventArgs e)
        {
            int n = 80;
            Tloc.Text = n.ToString();
            Lsel.Text = " SU SELECCION ES:MODULA - 2";
        }

        private void Btncobol_Click(object sender, EventArgs e)
        {
            int n = 107;
            Tloc.Text = n.ToString();
            Lsel.Text = "      SU SELECCION ES: COBOL";
        }

        private void Btncplus_Click(object sender, EventArgs e)
        {
            int n = 53;
            Tloc.Text = n.ToString();
            Lsel.Text = "      SU SELECCION ES: C ++";
        }

        private void Btndelphi_Click(object sender, EventArgs e)
        {
            int n = 118;
            Tloc.Text = n.ToString();
            Lsel.Text = "    SU SELECCION ES: DELPHI";
        }

        private void Btnhtml_Click(object sender, EventArgs e)
        {
            int n = 14;
            Tloc.Text = n.ToString();
            Lsel.Text = "      SU SELECCION ES: HTML";
        }

        private void Btnjava_Click(object sender, EventArgs e)
        {
            int n = 53;
            Tloc.Text = n.ToString();
            Lsel.Text = "     SU SELECCION ES: JAVA";
        }

        private void Btnvb_Click(object sender, EventArgs e)
        {
            int n = 24;
            Tloc.Text = n.ToString();
            Lsel.Text = "SU SELECCION ES:VISUAL BASIC";
        }

        private void Btnsql_Click(object sender, EventArgs e)
        {
            int n = 13;
            Tloc.Text = n.ToString();
            Lsel.Text = "       SU SELECCION ES: SQL";
        }

        private void Btnspreadsheet_Click(object sender, EventArgs e)
        {
            int n = 6;
            Tloc.Text = n.ToString();
            Lsel.Text = "SU SELECCION ES: SPREADSHEET";
        }

        private void Btnprolog_Click(object sender, EventArgs e)
        {
            int n = 64;
            Tloc.Text = n.ToString();
            Lsel.Text = "   SU SELECCION ES: PROLOG";
        }

        private void Btnlisp_Click(object sender, EventArgs e)
        {
            int n = 64;
            Tloc.Text = n.ToString();
            Lsel.Text = "     SU SELECCION ES: LISP";
        }

        private void Btnapl_Click(object sender, EventArgs e)
        {
            int n = 32;
            Tloc.Text = n.ToString();
            Lsel.Text = "      SU SELECCION ES: APL";
        }

        private void Btnbasic_Click(object sender, EventArgs e)
        {
            int n = 64;
            Tloc.Text = n.ToString();
            Lsel.Text = "     SU SELECCION ES: BASIC";
        }

        private void Btnquery_Click(object sender, EventArgs e)
        {
            int n = 13;
            Tloc.Text = n.ToString();
            Lsel.Text = "    SU SELECCION ES: QUERY";
        }

        private void Btnsmaltalk_Click(object sender, EventArgs e)
        {
            int n = 29;
            Tloc.Text = n.ToString();
            Lsel.Text = " SU SELECCION ES: SMALTALK";
        }

        private void Btngl_Click(object sender, EventArgs e)
        {
            int n = 40;
            Tloc.Text = n.ToString();
            Lsel.Text = "      SU SELECCION ES: 4GL";
        }

        private void btnada_Click(object sender, EventArgs e)
        {
            int n = 71;
            Tloc.Text = n.ToString();
            Lsel.Text = "      SU SELECCION ES: ADA";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Dispose();
        }

        private void Btncontinuar_Click(object sender, EventArgs e)
        {
            Calcular_kldc cal = new Calcular_kldc();
            cal.tlo2.Text = Tloc.Text;
            cal.Tlpf.Text = Tloc.Text;
            cal.Tpf.Text = Resultadopfa.Text;
            cal.l3.Text = Lsel.Text;
            this.Hide();
            cal.ShowDialog();            
        }
    }
}
