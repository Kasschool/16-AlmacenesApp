namespace AlmacenesApp
{
    partial class FrmDatosUsuarios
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
			this.TxtEmail = new System.Windows.Forms.TextBox();
			this.label1 = new System.Windows.Forms.Label();
			this.button1 = new System.Windows.Forms.Button();
			this.BtnGuardar = new System.Windows.Forms.Button();
			this.TxtClave = new System.Windows.Forms.TextBox();
			this.TxtNombre = new System.Windows.Forms.TextBox();
			this.LblClave = new System.Windows.Forms.Label();
			this.LblNombre = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// TxtEmail
			// 
			this.TxtEmail.Location = new System.Drawing.Point(68, 98);
			this.TxtEmail.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
			this.TxtEmail.Name = "TxtEmail";
			this.TxtEmail.PasswordChar = '*';
			this.TxtEmail.Size = new System.Drawing.Size(184, 20);
			this.TxtEmail.TabIndex = 29;
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.ForeColor = System.Drawing.Color.Purple;
			this.label1.Location = new System.Drawing.Point(9, 98);
			this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(37, 13);
			this.label1.TabIndex = 28;
			this.label1.Text = "Email";
			// 
			// button1
			// 
			this.button1.BackColor = System.Drawing.Color.LightGray;
			this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.button1.ForeColor = System.Drawing.Color.Purple;
			this.button1.Location = new System.Drawing.Point(164, 130);
			this.button1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(88, 23);
			this.button1.TabIndex = 27;
			this.button1.Text = "Cancelar";
			this.button1.UseVisualStyleBackColor = false;
			this.button1.Click += new System.EventHandler(this.button1_Click_1);
			// 
			// BtnGuardar
			// 
			this.BtnGuardar.BackColor = System.Drawing.Color.LightGray;
			this.BtnGuardar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.BtnGuardar.ForeColor = System.Drawing.Color.Purple;
			this.BtnGuardar.Location = new System.Drawing.Point(18, 130);
			this.BtnGuardar.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
			this.BtnGuardar.Name = "BtnGuardar";
			this.BtnGuardar.Size = new System.Drawing.Size(88, 23);
			this.BtnGuardar.TabIndex = 26;
			this.BtnGuardar.Text = "Guardar";
			this.BtnGuardar.UseVisualStyleBackColor = false;
			this.BtnGuardar.Click += new System.EventHandler(this.BtnGuardar_Click_1);
			// 
			// TxtClave
			// 
			this.TxtClave.Location = new System.Drawing.Point(68, 54);
			this.TxtClave.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
			this.TxtClave.Name = "TxtClave";
			this.TxtClave.PasswordChar = '*';
			this.TxtClave.Size = new System.Drawing.Size(184, 20);
			this.TxtClave.TabIndex = 25;
			// 
			// TxtNombre
			// 
			this.TxtNombre.Location = new System.Drawing.Point(68, 10);
			this.TxtNombre.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
			this.TxtNombre.Name = "TxtNombre";
			this.TxtNombre.Size = new System.Drawing.Size(184, 20);
			this.TxtNombre.TabIndex = 24;
			// 
			// LblClave
			// 
			this.LblClave.AutoSize = true;
			this.LblClave.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.LblClave.ForeColor = System.Drawing.Color.Purple;
			this.LblClave.Location = new System.Drawing.Point(9, 54);
			this.LblClave.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.LblClave.Name = "LblClave";
			this.LblClave.Size = new System.Drawing.Size(39, 13);
			this.LblClave.TabIndex = 23;
			this.LblClave.Text = "Clave";
			// 
			// LblNombre
			// 
			this.LblNombre.AutoSize = true;
			this.LblNombre.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.LblNombre.ForeColor = System.Drawing.Color.Purple;
			this.LblNombre.Location = new System.Drawing.Point(9, 13);
			this.LblNombre.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.LblNombre.Name = "LblNombre";
			this.LblNombre.Size = new System.Drawing.Size(50, 13);
			this.LblNombre.TabIndex = 22;
			this.LblNombre.Text = "Nombre";
			// 
			// FrmDatosUsuarios
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.Thistle;
			this.ClientSize = new System.Drawing.Size(298, 191);
			this.Controls.Add(this.TxtEmail);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.button1);
			this.Controls.Add(this.BtnGuardar);
			this.Controls.Add(this.TxtClave);
			this.Controls.Add(this.TxtNombre);
			this.Controls.Add(this.LblClave);
			this.Controls.Add(this.LblNombre);
			this.Name = "FrmDatosUsuarios";
			this.Text = "FrmDatosUsuarios";
			this.ResumeLayout(false);
			this.PerformLayout();

        }

		#endregion

		private System.Windows.Forms.TextBox TxtEmail;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Button button1;
		private System.Windows.Forms.Button BtnGuardar;
		private System.Windows.Forms.TextBox TxtClave;
		private System.Windows.Forms.TextBox TxtNombre;
		private System.Windows.Forms.Label LblClave;
		private System.Windows.Forms.Label LblNombre;
	}
}