
namespace copy_SIE
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.gb1 = new System.Windows.Forms.GroupBox();
            this.b3 = new System.Windows.Forms.Button();
            this.l3 = new System.Windows.Forms.Label();
            this.t3 = new System.Windows.Forms.TextBox();
            this.b2 = new System.Windows.Forms.Button();
            this.b1 = new System.Windows.Forms.Button();
            this.gb2 = new System.Windows.Forms.GroupBox();
            this.l4 = new System.Windows.Forms.Label();
            this.clb1 = new System.Windows.Forms.CheckedListBox();
            this.l2 = new System.Windows.Forms.Label();
            this.l1 = new System.Windows.Forms.Label();
            this.t1 = new System.Windows.Forms.TextBox();
            this.t2 = new System.Windows.Forms.TextBox();
            this.wb = new System.Windows.Forms.WebBrowser();
            this.gb1.SuspendLayout();
            this.gb2.SuspendLayout();
            this.SuspendLayout();
            // 
            // gb1
            // 
            this.gb1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gb1.BackColor = System.Drawing.Color.White;
            this.gb1.Controls.Add(this.b3);
            this.gb1.Controls.Add(this.l3);
            this.gb1.Controls.Add(this.t3);
            this.gb1.Controls.Add(this.b2);
            this.gb1.Controls.Add(this.b1);
            this.gb1.Location = new System.Drawing.Point(12, 687);
            this.gb1.Name = "gb1";
            this.gb1.Size = new System.Drawing.Size(1083, 54);
            this.gb1.TabIndex = 11;
            this.gb1.TabStop = false;
            // 
            // b3
            // 
            this.b3.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.b3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.b3.Location = new System.Drawing.Point(967, 8);
            this.b3.Name = "b3";
            this.b3.Size = new System.Drawing.Size(110, 31);
            this.b3.TabIndex = 6;
            this.b3.Text = "Enviar";
            this.b3.UseVisualStyleBackColor = true;
            this.b3.Click += new System.EventHandler(this.b3_Click);
            // 
            // l3
            // 
            this.l3.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.l3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.l3.Location = new System.Drawing.Point(466, 16);
            this.l3.Name = "l3";
            this.l3.Size = new System.Drawing.Size(51, 23);
            this.l3.TabIndex = 14;
            this.l3.Text = "Email:";
            this.l3.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // t3
            // 
            this.t3.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.t3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.t3.Location = new System.Drawing.Point(523, 16);
            this.t3.Name = "t3";
            this.t3.Size = new System.Drawing.Size(432, 22);
            this.t3.TabIndex = 5;
            // 
            // b2
            // 
            this.b2.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.b2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.b2.Location = new System.Drawing.Point(146, 11);
            this.b2.Name = "b2";
            this.b2.Size = new System.Drawing.Size(110, 31);
            this.b2.TabIndex = 4;
            this.b2.Text = ">>";
            this.b2.UseVisualStyleBackColor = true;
            this.b2.Click += new System.EventHandler(this.b2_Click_1);
            // 
            // b1
            // 
            this.b1.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.b1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.b1.Location = new System.Drawing.Point(16, 11);
            this.b1.Name = "b1";
            this.b1.Size = new System.Drawing.Size(110, 31);
            this.b1.TabIndex = 3;
            this.b1.Text = "Pegar";
            this.b1.UseVisualStyleBackColor = true;
            this.b1.Click += new System.EventHandler(this.b1_Click_1);
            // 
            // gb2
            // 
            this.gb2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gb2.BackColor = System.Drawing.Color.White;
            this.gb2.Controls.Add(this.l4);
            this.gb2.Controls.Add(this.clb1);
            this.gb2.Controls.Add(this.l2);
            this.gb2.Controls.Add(this.l1);
            this.gb2.Controls.Add(this.t1);
            this.gb2.Controls.Add(this.t2);
            this.gb2.Controls.Add(this.wb);
            this.gb2.Location = new System.Drawing.Point(12, 12);
            this.gb2.Name = "gb2";
            this.gb2.Size = new System.Drawing.Size(1083, 669);
            this.gb2.TabIndex = 12;
            this.gb2.TabStop = false;
            this.gb2.Enter += new System.EventHandler(this.gb2_Enter);
            // 
            // l4
            // 
            this.l4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.l4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.l4.Location = new System.Drawing.Point(6, 464);
            this.l4.Name = "l4";
            this.l4.Size = new System.Drawing.Size(69, 23);
            this.l4.TabIndex = 15;
            this.l4.Text = "Email:";
            // 
            // clb1
            // 
            this.clb1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.clb1.FormattingEnabled = true;
            this.clb1.Location = new System.Drawing.Point(6, 494);
            this.clb1.Name = "clb1";
            this.clb1.Size = new System.Drawing.Size(262, 169);
            this.clb1.TabIndex = 14;
            // 
            // l2
            // 
            this.l2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.l2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.l2.Location = new System.Drawing.Point(271, 517);
            this.l2.Name = "l2";
            this.l2.Size = new System.Drawing.Size(63, 23);
            this.l2.TabIndex = 13;
            this.l2.Text = "Mensaje:";
            this.l2.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // l1
            // 
            this.l1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.l1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.l1.Location = new System.Drawing.Point(271, 464);
            this.l1.Name = "l1";
            this.l1.Size = new System.Drawing.Size(60, 23);
            this.l1.TabIndex = 12;
            this.l1.Text = "Asunto:";
            this.l1.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // t1
            // 
            this.t1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.t1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.t1.Location = new System.Drawing.Point(274, 492);
            this.t1.Name = "t1";
            this.t1.Size = new System.Drawing.Size(792, 22);
            this.t1.TabIndex = 1;
            // 
            // t2
            // 
            this.t2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.t2.BackColor = System.Drawing.Color.White;
            this.t2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.t2.Location = new System.Drawing.Point(274, 545);
            this.t2.MaxLength = 0;
            this.t2.Multiline = true;
            this.t2.Name = "t2";
            this.t2.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.t2.Size = new System.Drawing.Size(792, 118);
            this.t2.TabIndex = 2;
            // 
            // wb
            // 
            this.wb.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.wb.Location = new System.Drawing.Point(6, 19);
            this.wb.MinimumSize = new System.Drawing.Size(20, 20);
            this.wb.Name = "wb";
            this.wb.Size = new System.Drawing.Size(1060, 439);
            this.wb.TabIndex = 7;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1107, 747);
            this.Controls.Add(this.gb2);
            this.Controls.Add(this.gb1);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Copy_SIE";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.gb1.ResumeLayout(false);
            this.gb1.PerformLayout();
            this.gb2.ResumeLayout(false);
            this.gb2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.GroupBox gb1;
        private System.Windows.Forms.Button b2;
        private System.Windows.Forms.Button b1;
        private System.Windows.Forms.GroupBox gb2;
        private System.Windows.Forms.WebBrowser wb;
        private System.Windows.Forms.Label l2;
        private System.Windows.Forms.Label l1;
        private System.Windows.Forms.TextBox t1;
        private System.Windows.Forms.TextBox t2;
        private System.Windows.Forms.Button b3;
        private System.Windows.Forms.Label l3;
        private System.Windows.Forms.TextBox t3;
        private System.Windows.Forms.CheckedListBox clb1;
        private System.Windows.Forms.Label l4;
    }
}

