namespace NetKP
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.buttonShowEdges = new System.Windows.Forms.Button();
            this.buttonGamil = new System.Windows.Forms.Button();
            this.buttonClear = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // buttonShowEdges
            // 
            this.buttonShowEdges.Location = new System.Drawing.Point(12, 12);
            this.buttonShowEdges.Name = "buttonShowEdges";
            this.buttonShowEdges.Size = new System.Drawing.Size(141, 27);
            this.buttonShowEdges.TabIndex = 0;
            this.buttonShowEdges.Text = "Показать граф";
            this.buttonShowEdges.UseVisualStyleBackColor = true;
            this.buttonShowEdges.Click += new System.EventHandler(this.buttonShowEdges_Click);
            // 
            // buttonGamil
            // 
            this.buttonGamil.Location = new System.Drawing.Point(178, 12);
            this.buttonGamil.Name = "buttonGamil";
            this.buttonGamil.Size = new System.Drawing.Size(141, 27);
            this.buttonGamil.TabIndex = 1;
            this.buttonGamil.Text = "Составить цикл";
            this.buttonGamil.UseVisualStyleBackColor = true;
            this.buttonGamil.Click += new System.EventHandler(this.buttonGamil_Click);
            // 
            // buttonClear
            // 
            this.buttonClear.Location = new System.Drawing.Point(337, 12);
            this.buttonClear.Name = "buttonClear";
            this.buttonClear.Size = new System.Drawing.Size(141, 27);
            this.buttonClear.TabIndex = 2;
            this.buttonClear.Text = "Очистить поле";
            this.buttonClear.UseVisualStyleBackColor = true;
            this.buttonClear.Click += new System.EventHandler(this.buttonClear_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.buttonClear);
            this.Controls.Add(this.buttonGamil);
            this.Controls.Add(this.buttonShowEdges);
            this.Name = "Form1";
            this.Text = "Graph Editor";
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.Form1_Paint);
            this.MouseClick += new System.Windows.Forms.MouseEventHandler(this.Form1_MouseClick);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button buttonShowEdges;
        private System.Windows.Forms.Button buttonGamil;
        private System.Windows.Forms.Button buttonClear;
    }
}
