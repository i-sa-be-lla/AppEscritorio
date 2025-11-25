namespace AppEscritorio
{
    partial class FmExpedienteAlumno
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
            this.lbNombreCompleto = new System.Windows.Forms.Label();
            this.lbFechaNacimiento = new System.Windows.Forms.Label();
            this.lbDireccion = new System.Windows.Forms.Label();
            this.txtNomComp = new System.Windows.Forms.TextBox();
            this.txtFechNac = new System.Windows.Forms.TextBox();
            this.txtDirec = new System.Windows.Forms.TextBox();
            this.lbhrs = new System.Windows.Forms.Label();
            this.rbVespertino = new System.Windows.Forms.RadioButton();
            this.rbMat = new System.Windows.Forms.RadioButton();
            this.lbEdo = new System.Windows.Forms.Label();
            this.cbEdo = new System.Windows.Forms.ComboBox();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lbNombreCompleto
            // 
            this.lbNombreCompleto.AutoSize = true;
            this.lbNombreCompleto.Location = new System.Drawing.Point(13, 39);
            this.lbNombreCompleto.Name = "lbNombreCompleto";
            this.lbNombreCompleto.Size = new System.Drawing.Size(91, 13);
            this.lbNombreCompleto.TabIndex = 0;
            this.lbNombreCompleto.Text = "Nombre Completo";
            // 
            // lbFechaNacimiento
            // 
            this.lbFechaNacimiento.AutoSize = true;
            this.lbFechaNacimiento.Location = new System.Drawing.Point(13, 107);
            this.lbFechaNacimiento.Name = "lbFechaNacimiento";
            this.lbFechaNacimiento.Size = new System.Drawing.Size(108, 13);
            this.lbFechaNacimiento.TabIndex = 1;
            this.lbFechaNacimiento.Text = "Fecha de Nacimiento";
            // 
            // lbDireccion
            // 
            this.lbDireccion.AutoSize = true;
            this.lbDireccion.Location = new System.Drawing.Point(13, 178);
            this.lbDireccion.Name = "lbDireccion";
            this.lbDireccion.Size = new System.Drawing.Size(52, 13);
            this.lbDireccion.TabIndex = 2;
            this.lbDireccion.Text = "Direccion";
            // 
            // txtNomComp
            // 
            this.txtNomComp.Location = new System.Drawing.Point(13, 69);
            this.txtNomComp.Name = "txtNomComp";
            this.txtNomComp.Size = new System.Drawing.Size(300, 20);
            this.txtNomComp.TabIndex = 3;
            // 
            // txtFechNac
            // 
            this.txtFechNac.Location = new System.Drawing.Point(16, 141);
            this.txtFechNac.Name = "txtFechNac";
            this.txtFechNac.Size = new System.Drawing.Size(100, 20);
            this.txtFechNac.TabIndex = 4;
            // 
            // txtDirec
            // 
            this.txtDirec.Location = new System.Drawing.Point(16, 206);
            this.txtDirec.Name = "txtDirec";
            this.txtDirec.Size = new System.Drawing.Size(300, 20);
            this.txtDirec.TabIndex = 5;
            // 
            // lbhrs
            // 
            this.lbhrs.AutoSize = true;
            this.lbhrs.Location = new System.Drawing.Point(423, 28);
            this.lbhrs.Name = "lbhrs";
            this.lbhrs.Size = new System.Drawing.Size(46, 13);
            this.lbhrs.TabIndex = 6;
            this.lbhrs.Text = "Horarios";
            // 
            // rbVespertino
            // 
            this.rbVespertino.AutoSize = true;
            this.rbVespertino.Location = new System.Drawing.Point(426, 107);
            this.rbVespertino.Name = "rbVespertino";
            this.rbVespertino.Size = new System.Drawing.Size(75, 17);
            this.rbVespertino.TabIndex = 8;
            this.rbVespertino.TabStop = true;
            this.rbVespertino.Text = "Vespertino";
            this.rbVespertino.UseVisualStyleBackColor = true;
            // 
            // rbMat
            // 
            this.rbMat.AutoSize = true;
            this.rbMat.Location = new System.Drawing.Point(426, 69);
            this.rbMat.Name = "rbMat";
            this.rbMat.Size = new System.Drawing.Size(66, 17);
            this.rbMat.TabIndex = 9;
            this.rbMat.TabStop = true;
            this.rbMat.Text = "Matutino";
            this.rbMat.UseVisualStyleBackColor = true;
            // 
            // lbEdo
            // 
            this.lbEdo.AutoSize = true;
            this.lbEdo.Location = new System.Drawing.Point(13, 263);
            this.lbEdo.Name = "lbEdo";
            this.lbEdo.Size = new System.Drawing.Size(40, 13);
            this.lbEdo.TabIndex = 10;
            this.lbEdo.Text = "Estado";
            // 
            // cbEdo
            // 
            this.cbEdo.FormattingEnabled = true;
            this.cbEdo.Items.AddRange(new object[] {
            "Ciudad de Mexico",
            "Aguascalientes",
            "Baja California",
            "Baja California Sur",
            "Campeche",
            "Chiapas",
            "Chihuahua",
            "Coahuila de Zaragoza",
            "Colima",
            "Durango",
            "Guanajuato",
            "Guerrero",
            "Hidalgo",
            "Jalisco",
            "Mexico",
            "Michoacan de Ocampo",
            "Morelos",
            "Nayarit",
            "Nuevo Leon",
            "Oaxaca",
            "Puebla",
            "Queretaro Arteaga",
            "Quintana Roo",
            "San Luis Potosi",
            "Sinaloa",
            "Sonora",
            "Tabasco",
            "Tamaulipas",
            "Tlaxcala",
            "Veracruz",
            "Yucatan",
            "Zacatecas"});
            this.cbEdo.Location = new System.Drawing.Point(16, 306);
            this.cbEdo.Name = "cbEdo";
            this.cbEdo.Size = new System.Drawing.Size(121, 21);
            this.cbEdo.TabIndex = 11;
            // 
            // btnGuardar
            // 
            this.btnGuardar.BackColor = System.Drawing.SystemColors.Info;
            this.btnGuardar.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.btnGuardar.Location = new System.Drawing.Point(417, 304);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(75, 23);
            this.btnGuardar.TabIndex = 12;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = false;
            // 
            // FmExpedienteAlumno
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.cbEdo);
            this.Controls.Add(this.lbEdo);
            this.Controls.Add(this.rbMat);
            this.Controls.Add(this.rbVespertino);
            this.Controls.Add(this.lbhrs);
            this.Controls.Add(this.txtDirec);
            this.Controls.Add(this.txtFechNac);
            this.Controls.Add(this.txtNomComp);
            this.Controls.Add(this.lbDireccion);
            this.Controls.Add(this.lbFechaNacimiento);
            this.Controls.Add(this.lbNombreCompleto);
            this.Name = "FmExpedienteAlumno";
            this.Text = "Expediente de alumno";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbNombreCompleto;
        private System.Windows.Forms.Label lbFechaNacimiento;
        private System.Windows.Forms.Label lbDireccion;
        private System.Windows.Forms.TextBox txtNomComp;
        private System.Windows.Forms.TextBox txtFechNac;
        private System.Windows.Forms.TextBox txtDirec;
        private System.Windows.Forms.Label lbhrs;
        private System.Windows.Forms.RadioButton rbVespertino;
        private System.Windows.Forms.RadioButton rbMat;
        private System.Windows.Forms.Label lbEdo;
        private System.Windows.Forms.ComboBox cbEdo;
        private System.Windows.Forms.Button btnGuardar;
    }
}

