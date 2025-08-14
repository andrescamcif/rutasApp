// Archivo: Form1.Designer.cs
using System.Drawing;

namespace rutasApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ComboBox cmbOrigen;
        private System.Windows.Forms.ComboBox cmbDestino;
        private System.Windows.Forms.Button btnDijkstra;
        private System.Windows.Forms.Button btnFloyd;
        private System.Windows.Forms.Button btnWarshall;
        private System.Windows.Forms.TextBox txtResultado;
        private System.Windows.Forms.PictureBox picMapa;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.cmbOrigen = new System.Windows.Forms.ComboBox();
            this.cmbDestino = new System.Windows.Forms.ComboBox();
            this.btnDijkstra = new System.Windows.Forms.Button();
            this.btnFloyd = new System.Windows.Forms.Button();
            this.btnWarshall = new System.Windows.Forms.Button();
            this.txtResultado = new System.Windows.Forms.TextBox();
            this.picMapa = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.picMapa)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbOrigen
            // 
            this.cmbOrigen.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOrigen.FormattingEnabled = true;
            this.cmbOrigen.Location = new System.Drawing.Point(20, 20);
            this.cmbOrigen.Name = "cmbOrigen";
            this.cmbOrigen.Size = new System.Drawing.Size(180, 21);
            this.cmbOrigen.TabIndex = 0;
            // 
            // cmbDestino
            // 
            this.cmbDestino.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDestino.FormattingEnabled = true;
            this.cmbDestino.Location = new System.Drawing.Point(220, 20);
            this.cmbDestino.Name = "cmbDestino";
            this.cmbDestino.Size = new System.Drawing.Size(180, 21);
            this.cmbDestino.TabIndex = 1;
            // 
            // btnDijkstra
            // 
            this.btnDijkstra.Location = new System.Drawing.Point(420, 20);
            this.btnDijkstra.Name = "btnDijkstra";
            this.btnDijkstra.Size = new System.Drawing.Size(75, 23);
            this.btnDijkstra.TabIndex = 2;
            this.btnDijkstra.Text = "Dijkstra";
            this.btnDijkstra.UseVisualStyleBackColor = true;
            this.btnDijkstra.Click += new System.EventHandler(this.btnDijkstra_Click);
            // 
            // btnFloyd
            // 
            this.btnFloyd.Location = new System.Drawing.Point(510, 20);
            this.btnFloyd.Name = "btnFloyd";
            this.btnFloyd.Size = new System.Drawing.Size(75, 23);
            this.btnFloyd.TabIndex = 3;
            this.btnFloyd.Text = "Floyd";
            this.btnFloyd.UseVisualStyleBackColor = true;
            this.btnFloyd.Click += new System.EventHandler(this.btnFloyd_Click);
            // 
            // btnWarshall
            // 
            this.btnWarshall.Location = new System.Drawing.Point(600, 20);
            this.btnWarshall.Name = "btnWarshall";
            this.btnWarshall.Size = new System.Drawing.Size(75, 23);
            this.btnWarshall.TabIndex = 4;
            this.btnWarshall.Text = "Warshall";
            this.btnWarshall.UseVisualStyleBackColor = true;
            this.btnWarshall.Click += new System.EventHandler(this.btnWarshall_Click);
            // 
            // txtResultado
            // 
            this.txtResultado.Location = new System.Drawing.Point(20, 60);
            this.txtResultado.Multiline = true;
            this.txtResultado.Name = "txtResultado";
            this.txtResultado.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtResultado.Size = new System.Drawing.Size(655, 100);
            this.txtResultado.TabIndex = 5;
            // 
            // picMapa
            // 
            this.picMapa.Image = ((System.Drawing.Image)(resources.GetObject("picMapa.Image")));
            this.picMapa.Location = new System.Drawing.Point(57, 160);
            this.picMapa.Name = "picMapa";
            this.picMapa.Size = new System.Drawing.Size(545, 445);
            this.picMapa.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picMapa.TabIndex = 6;
            this.picMapa.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(700, 600);
            this.Controls.Add(this.cmbOrigen);
            this.Controls.Add(this.cmbDestino);
            this.Controls.Add(this.btnDijkstra);
            this.Controls.Add(this.btnFloyd);
            this.Controls.Add(this.btnWarshall);
            this.Controls.Add(this.txtResultado);
            this.Controls.Add(this.picMapa);
            this.Name = "Form1";
            this.Text = "Sistema de Rutas Inteligentes";
            ((System.ComponentModel.ISupportInitialize)(this.picMapa)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
