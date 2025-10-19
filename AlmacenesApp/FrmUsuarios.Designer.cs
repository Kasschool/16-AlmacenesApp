namespace AlmacenesApp
{
    partial class FrmUsuarios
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmUsuarios));
			this.BtnBuscar = new System.Windows.Forms.Button();
			this.label2 = new System.Windows.Forms.Label();
			this.BtnEliminar = new System.Windows.Forms.Button();
			this.BtnCancelar = new System.Windows.Forms.Button();
			this.DtgDatos = new System.Windows.Forms.DataGridView();
			this.BtnAgregar = new System.Windows.Forms.Button();
			this.TxtBuscar = new System.Windows.Forms.TextBox();
			this.label1 = new System.Windows.Forms.Label();
			this.Busc = new System.Windows.Forms.Button();
			((System.ComponentModel.ISupportInitialize)(this.DtgDatos)).BeginInit();
			this.SuspendLayout();
			// 
			// BtnBuscar
			// 
			this.BtnBuscar.Location = new System.Drawing.Point(715, 51);
			this.BtnBuscar.Name = "BtnBuscar";
			this.BtnBuscar.Size = new System.Drawing.Size(75, 23);
			this.BtnBuscar.TabIndex = 4;
			this.BtnBuscar.Text = "Buscar";
			this.BtnBuscar.UseVisualStyleBackColor = true;
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.ForeColor = System.Drawing.Color.Purple;
			this.label2.Location = new System.Drawing.Point(24, 6);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(128, 25);
			this.label2.TabIndex = 51;
			this.label2.Text = "USUARIOS";
			// 
			// BtnEliminar
			// 
			this.BtnEliminar.BackColor = System.Drawing.Color.LightGray;
			this.BtnEliminar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.BtnEliminar.ForeColor = System.Drawing.Color.Purple;
			this.BtnEliminar.Location = new System.Drawing.Point(511, 92);
			this.BtnEliminar.Name = "BtnEliminar";
			this.BtnEliminar.Size = new System.Drawing.Size(75, 23);
			this.BtnEliminar.TabIndex = 50;
			this.BtnEliminar.Text = "Eliminar";
			this.BtnEliminar.UseVisualStyleBackColor = false;
			this.BtnEliminar.Click += new System.EventHandler(this.BtnEliminar_Click);
			// 
			// BtnCancelar
			// 
			this.BtnCancelar.BackColor = System.Drawing.Color.LightGray;
			this.BtnCancelar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.BtnCancelar.ForeColor = System.Drawing.Color.Purple;
			this.BtnCancelar.Location = new System.Drawing.Point(410, 359);
			this.BtnCancelar.Name = "BtnCancelar";
			this.BtnCancelar.Size = new System.Drawing.Size(96, 23);
			this.BtnCancelar.TabIndex = 49;
			this.BtnCancelar.Text = "Cancelar";
			this.BtnCancelar.UseVisualStyleBackColor = false;
			this.BtnCancelar.Click += new System.EventHandler(this.BtnCancelar_Click_1);
			// 
			// DtgDatos
			// 
			this.DtgDatos.AllowUserToAddRows = false;
			this.DtgDatos.BackgroundColor = System.Drawing.Color.WhiteSmoke;
			this.DtgDatos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.DtgDatos.Location = new System.Drawing.Point(11, 92);
			this.DtgDatos.Margin = new System.Windows.Forms.Padding(2);
			this.DtgDatos.Name = "DtgDatos";
			this.DtgDatos.ReadOnly = true;
			this.DtgDatos.RowHeadersWidth = 62;
			this.DtgDatos.RowTemplate.Height = 28;
			this.DtgDatos.Size = new System.Drawing.Size(495, 262);
			this.DtgDatos.TabIndex = 48;
			// 
			// BtnAgregar
			// 
			this.BtnAgregar.BackColor = System.Drawing.Color.LightGray;
			this.BtnAgregar.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("BtnAgregar.BackgroundImage")));
			this.BtnAgregar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
			this.BtnAgregar.ForeColor = System.Drawing.Color.Purple;
			this.BtnAgregar.Location = new System.Drawing.Point(11, 359);
			this.BtnAgregar.Margin = new System.Windows.Forms.Padding(2);
			this.BtnAgregar.Name = "BtnAgregar";
			this.BtnAgregar.Size = new System.Drawing.Size(28, 25);
			this.BtnAgregar.TabIndex = 47;
			this.BtnAgregar.UseVisualStyleBackColor = false;
			this.BtnAgregar.Click += new System.EventHandler(this.BtnAgregar_Click_1);
			// 
			// TxtBuscar
			// 
			this.TxtBuscar.BackColor = System.Drawing.Color.White;
			this.TxtBuscar.Location = new System.Drawing.Point(80, 52);
			this.TxtBuscar.Margin = new System.Windows.Forms.Padding(2);
			this.TxtBuscar.Multiline = true;
			this.TxtBuscar.Name = "TxtBuscar";
			this.TxtBuscar.Size = new System.Drawing.Size(341, 25);
			this.TxtBuscar.TabIndex = 46;
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.ForeColor = System.Drawing.Color.Purple;
			this.label1.Location = new System.Drawing.Point(20, 55);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(55, 16);
			this.label1.TabIndex = 45;
			this.label1.Text = "Buscar";
			// 
			// Busc
			// 
			this.Busc.BackColor = System.Drawing.Color.LightGray;
			this.Busc.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("Busc.BackgroundImage")));
			this.Busc.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
			this.Busc.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Bold);
			this.Busc.ForeColor = System.Drawing.Color.Purple;
			this.Busc.Location = new System.Drawing.Point(434, 52);
			this.Busc.Margin = new System.Windows.Forms.Padding(2);
			this.Busc.Name = "Busc";
			this.Busc.Size = new System.Drawing.Size(28, 25);
			this.Busc.TabIndex = 52;
			this.Busc.UseVisualStyleBackColor = false;
			this.Busc.Click += new System.EventHandler(this.Busc_Click);
			// 
			// FrmUsuarios
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.Thistle;
			this.ClientSize = new System.Drawing.Size(599, 401);
			this.Controls.Add(this.Busc);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.BtnEliminar);
			this.Controls.Add(this.BtnCancelar);
			this.Controls.Add(this.DtgDatos);
			this.Controls.Add(this.BtnAgregar);
			this.Controls.Add(this.TxtBuscar);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.BtnBuscar);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			this.Name = "FrmUsuarios";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Form2";
			((System.ComponentModel.ISupportInitialize)(this.DtgDatos)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button BtnBuscar;
		internal System.Windows.Forms.Label label2;
		private System.Windows.Forms.Button BtnEliminar;
		private System.Windows.Forms.Button BtnCancelar;
		private System.Windows.Forms.DataGridView DtgDatos;
		private System.Windows.Forms.Button BtnAgregar;
		private System.Windows.Forms.TextBox TxtBuscar;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Button Busc;
	}
}