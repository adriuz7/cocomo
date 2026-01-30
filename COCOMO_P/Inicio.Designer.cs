namespace COCOMO
{
    partial class Inicio
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Inicio));
            this.Btnsp = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Btnsp
            // 
            this.Btnsp.BackColor = System.Drawing.Color.Transparent;
            this.Btnsp.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.Btnsp.Font = new System.Drawing.Font("NFL Seattle Seahawks Flat", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btnsp.ForeColor = System.Drawing.Color.FloralWhite;
            this.Btnsp.Location = new System.Drawing.Point(402, 411);
            this.Btnsp.Name = "Btnsp";
            this.Btnsp.Size = new System.Drawing.Size(157, 53);
            this.Btnsp.TabIndex = 33;
            this.Btnsp.Text = "INICIAR";
            this.Btnsp.UseVisualStyleBackColor = false;
            this.Btnsp.Click += new System.EventHandler(this.Btnsp_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Transparent;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button1.Font = new System.Drawing.Font("NFL Seattle Seahawks Flat", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.FloralWhite;
            this.button1.Location = new System.Drawing.Point(397, 539);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(165, 108);
            this.button1.TabIndex = 34;
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Inicio
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(961, 718);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.Btnsp);
            this.MaximumSize = new System.Drawing.Size(977, 757);
            this.MinimumSize = new System.Drawing.Size(977, 757);
            this.Name = "Inicio";
            this.Text = "Inicio";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button Btnsp;
        private System.Windows.Forms.Button button1;
    }
}