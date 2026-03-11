namespace GestionOdontoMesLGForm
{
    partial class NuevoPacienteForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(NuevoPacienteForm));
            this.label1 = new System.Windows.Forms.Label();
            this.txtCedula = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.dtpFechaNac = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.txtNombrePaciente = new System.Windows.Forms.TextBox();
            this.txtAlergias = new System.Windows.Forms.Label();
            this.clbAlergias = new System.Windows.Forms.CheckedListBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtEmailPaciente = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtTelefonoPaciente = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtHistorialMed = new System.Windows.Forms.TextBox();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtBuscarAlergia = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.btnEliminarAlergia = new System.Windows.Forms.Button();
            this.btnAgregarAlergia = new System.Windows.Forms.Button();
            this.txtNuevaAlergia = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(59, 17);
            this.label1.TabIndex = 0;
            this.label1.Text = "Cédula";
            // 
            // txtCedula
            // 
            this.txtCedula.Location = new System.Drawing.Point(15, 46);
            this.txtCedula.Multiline = true;
            this.txtCedula.Name = "txtCedula";
            this.txtCedula.Size = new System.Drawing.Size(217, 33);
            this.txtCedula.TabIndex = 1;
            this.txtCedula.TextChanged += new System.EventHandler(this.txtCedula_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(252, 26);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(161, 17);
            this.label2.TabIndex = 2;
            this.label2.Text = "Fecha de Nacimiento";
            // 
            // dtpFechaNac
            // 
            this.dtpFechaNac.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpFechaNac.Location = new System.Drawing.Point(255, 57);
            this.dtpFechaNac.Name = "dtpFechaNac";
            this.dtpFechaNac.Size = new System.Drawing.Size(191, 22);
            this.dtpFechaNac.TabIndex = 3;
            this.dtpFechaNac.ValueChanged += new System.EventHandler(this.dtpFechaNac_ValueChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(12, 102);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(139, 17);
            this.label3.TabIndex = 4;
            this.label3.Text = "Nombre Completo";
            // 
            // txtNombrePaciente
            // 
            this.txtNombrePaciente.Location = new System.Drawing.Point(15, 122);
            this.txtNombrePaciente.Multiline = true;
            this.txtNombrePaciente.Name = "txtNombrePaciente";
            this.txtNombrePaciente.Size = new System.Drawing.Size(440, 33);
            this.txtNombrePaciente.TabIndex = 5;
            this.txtNombrePaciente.TextChanged += new System.EventHandler(this.txtNombrePaciente_TextChanged);
            // 
            // txtAlergias
            // 
            this.txtAlergias.AutoSize = true;
            this.txtAlergias.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAlergias.Location = new System.Drawing.Point(12, 174);
            this.txtAlergias.Name = "txtAlergias";
            this.txtAlergias.Size = new System.Drawing.Size(357, 17);
            this.txtAlergias.TabIndex = 6;
            this.txtAlergias.Text = "Por favor, seleccionar las alergias del paciente.";
            this.txtAlergias.Click += new System.EventHandler(this.txtAlergias_Click);
            // 
            // clbAlergias
            // 
            this.clbAlergias.FormattingEnabled = true;
            this.clbAlergias.Location = new System.Drawing.Point(485, 51);
            this.clbAlergias.Name = "clbAlergias";
            this.clbAlergias.Size = new System.Drawing.Size(307, 140);
            this.clbAlergias.TabIndex = 8;
            this.clbAlergias.SelectedIndexChanged += new System.EventHandler(this.clbAlergias_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(482, 26);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(161, 17);
            this.label4.TabIndex = 9;
            this.label4.Text = "Alergias Registradas";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(12, 214);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(48, 17);
            this.label6.TabIndex = 13;
            this.label6.Text = "Email";
            // 
            // txtEmailPaciente
            // 
            this.txtEmailPaciente.Location = new System.Drawing.Point(15, 234);
            this.txtEmailPaciente.Multiline = true;
            this.txtEmailPaciente.Name = "txtEmailPaciente";
            this.txtEmailPaciente.Size = new System.Drawing.Size(440, 33);
            this.txtEmailPaciente.TabIndex = 14;
            this.txtEmailPaciente.TextChanged += new System.EventHandler(this.txtEmailPaciente_TextChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(12, 295);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(71, 17);
            this.label7.TabIndex = 15;
            this.label7.Text = "Teléfono";
            // 
            // txtTelefonoPaciente
            // 
            this.txtTelefonoPaciente.Location = new System.Drawing.Point(15, 315);
            this.txtTelefonoPaciente.Multiline = true;
            this.txtTelefonoPaciente.Name = "txtTelefonoPaciente";
            this.txtTelefonoPaciente.Size = new System.Drawing.Size(440, 33);
            this.txtTelefonoPaciente.TabIndex = 16;
            this.txtTelefonoPaciente.TextChanged += new System.EventHandler(this.txtTelefonoPaciente_TextChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(12, 371);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(125, 17);
            this.label8.TabIndex = 17;
            this.label8.Text = "Historial Médico";
            // 
            // txtHistorialMed
            // 
            this.txtHistorialMed.Location = new System.Drawing.Point(15, 391);
            this.txtHistorialMed.Multiline = true;
            this.txtHistorialMed.Name = "txtHistorialMed";
            this.txtHistorialMed.Size = new System.Drawing.Size(777, 84);
            this.txtHistorialMed.TabIndex = 18;
            this.txtHistorialMed.TextChanged += new System.EventHandler(this.txtHistorialMed_TextChanged);
            // 
            // btnGuardar
            // 
            this.btnGuardar.BackColor = System.Drawing.Color.DarkCyan;
            this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnGuardar.Font = new System.Drawing.Font("Arial Rounded MT Bold", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGuardar.ForeColor = System.Drawing.SystemColors.Control;
            this.btnGuardar.Location = new System.Drawing.Point(424, 495);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(91, 39);
            this.btnGuardar.TabIndex = 19;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = false;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.BackColor = System.Drawing.Color.Silver;
            this.btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnCancelar.Font = new System.Drawing.Font("Arial Rounded MT Bold", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelar.ForeColor = System.Drawing.SystemColors.Desktop;
            this.btnCancelar.Location = new System.Drawing.Point(303, 495);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(91, 39);
            this.btnCancelar.TabIndex = 20;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = false;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(255, 549);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(295, 154);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 21;
            this.pictureBox1.TabStop = false;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(482, 214);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(118, 17);
            this.label9.TabIndex = 22;
            this.label9.Text = "Buscar Alergia";
            // 
            // txtBuscarAlergia
            // 
            this.txtBuscarAlergia.Location = new System.Drawing.Point(485, 234);
            this.txtBuscarAlergia.Multiline = true;
            this.txtBuscarAlergia.Name = "txtBuscarAlergia";
            this.txtBuscarAlergia.Size = new System.Drawing.Size(316, 33);
            this.txtBuscarAlergia.TabIndex = 23;
            this.txtBuscarAlergia.TextChanged += new System.EventHandler(this.txtBuscarAlergia_TextChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(482, 295);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(184, 17);
            this.label5.TabIndex = 10;
            this.label5.Text = "Registrar Nueva Alergia";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // btnEliminarAlergia
            // 
            this.btnEliminarAlergia.BackColor = System.Drawing.Color.Crimson;
            this.btnEliminarAlergia.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnEliminarAlergia.Font = new System.Drawing.Font("Arial Rounded MT Bold", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEliminarAlergia.ForeColor = System.Drawing.SystemColors.Control;
            this.btnEliminarAlergia.Location = new System.Drawing.Point(719, 331);
            this.btnEliminarAlergia.Name = "btnEliminarAlergia";
            this.btnEliminarAlergia.Size = new System.Drawing.Size(82, 39);
            this.btnEliminarAlergia.TabIndex = 25;
            this.btnEliminarAlergia.Text = "Eliminar";
            this.btnEliminarAlergia.UseVisualStyleBackColor = false;
            this.btnEliminarAlergia.Click += new System.EventHandler(this.btnEliminarAlergia_Click);
            // 
            // btnAgregarAlergia
            // 
            this.btnAgregarAlergia.BackColor = System.Drawing.Color.DarkCyan;
            this.btnAgregarAlergia.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnAgregarAlergia.Font = new System.Drawing.Font("Arial Rounded MT Bold", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAgregarAlergia.ForeColor = System.Drawing.SystemColors.Control;
            this.btnAgregarAlergia.Location = new System.Drawing.Point(719, 273);
            this.btnAgregarAlergia.Name = "btnAgregarAlergia";
            this.btnAgregarAlergia.Size = new System.Drawing.Size(82, 39);
            this.btnAgregarAlergia.TabIndex = 12;
            this.btnAgregarAlergia.Text = "Agregar";
            this.btnAgregarAlergia.UseVisualStyleBackColor = false;
            this.btnAgregarAlergia.Click += new System.EventHandler(this.btnAgregarAlergia_Click);
            // 
            // txtNuevaAlergia
            // 
            this.txtNuevaAlergia.Location = new System.Drawing.Point(485, 315);
            this.txtNuevaAlergia.Multiline = true;
            this.txtNuevaAlergia.Name = "txtNuevaAlergia";
            this.txtNuevaAlergia.Size = new System.Drawing.Size(212, 33);
            this.txtNuevaAlergia.TabIndex = 11;
            this.txtNuevaAlergia.TextChanged += new System.EventHandler(this.txtNuevaAlergia_TextChanged);
            // 
            // NuevoPacienteForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(823, 712);
            this.Controls.Add(this.btnEliminarAlergia);
            this.Controls.Add(this.txtBuscarAlergia);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.txtHistorialMed);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.txtTelefonoPaciente);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.txtEmailPaciente);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.btnAgregarAlergia);
            this.Controls.Add(this.txtNuevaAlergia);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.clbAlergias);
            this.Controls.Add(this.txtAlergias);
            this.Controls.Add(this.txtNombrePaciente);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dtpFechaNac);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtCedula);
            this.Controls.Add(this.label1);
            this.Name = "NuevoPacienteForm";
            this.Text = "NuevoPacienteForm";
            this.Load += new System.EventHandler(this.NuevoPacienteForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtCedula;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtpFechaNac;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtNombrePaciente;
        private System.Windows.Forms.Label txtAlergias;
        private System.Windows.Forms.CheckedListBox clbAlergias;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtEmailPaciente;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtTelefonoPaciente;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtHistorialMed;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtBuscarAlergia;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnEliminarAlergia;
        private System.Windows.Forms.Button btnAgregarAlergia;
        private System.Windows.Forms.TextBox txtNuevaAlergia;
    }
}