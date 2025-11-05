namespace pry_TabordaSp1
{
    partial class FrmRegistro
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblNombre = new Label();
            lblContraseña = new Label();
            lblModulo = new Label();
            btnAceptar = new Button();
            txtNombre = new TextBox();
            txtContraseña = new TextBox();
            btnCancelar = new Button();
            lstSeccion = new ListBox();
            SuspendLayout();
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNombre.Location = new Point(79, 71);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(81, 25);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Nombre";
            // 
            // lblContraseña
            // 
            lblContraseña.AutoSize = true;
            lblContraseña.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblContraseña.Location = new Point(47, 124);
            lblContraseña.Name = "lblContraseña";
            lblContraseña.Size = new Size(113, 25);
            lblContraseña.TabIndex = 1;
            lblContraseña.Text = "Contraseña ";
            lblContraseña.Click += label2_Click;
            // 
            // lblModulo
            // 
            lblModulo.AutoSize = true;
            lblModulo.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblModulo.Location = new Point(69, 184);
            lblModulo.Name = "lblModulo";
            lblModulo.Size = new Size(78, 25);
            lblModulo.TabIndex = 2;
            lblModulo.Text = "Modulo";
            // 
            // btnAceptar
            // 
            btnAceptar.Location = new Point(257, 255);
            btnAceptar.Margin = new Padding(3, 4, 3, 4);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(86, 31);
            btnAceptar.TabIndex = 3;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = true;
            btnAceptar.Click += btnAceptar_Click;
            // 
            // txtNombre
            // 
            txtNombre.BackColor = SystemColors.ControlLightLight;
            txtNombre.ForeColor = SystemColors.MenuHighlight;
            txtNombre.Location = new Point(194, 71);
            txtNombre.Margin = new Padding(3, 4, 3, 4);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(131, 27);
            txtNombre.TabIndex = 4;
            // 
            // txtContraseña
            // 
            txtContraseña.ForeColor = SystemColors.MenuHighlight;
            txtContraseña.Location = new Point(194, 124);
            txtContraseña.Margin = new Padding(3, 4, 3, 4);
            txtContraseña.Name = "txtContraseña";
            txtContraseña.Size = new Size(131, 27);
            txtContraseña.TabIndex = 5;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(363, 255);
            btnCancelar.Margin = new Padding(3, 4, 3, 4);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(86, 31);
            btnCancelar.TabIndex = 6;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // lstSeccion
            // 
            lstSeccion.FormattingEnabled = true;
            lstSeccion.Items.AddRange(new object[] { "ADM", "VTA", "SIST", "COM" });
            lstSeccion.Location = new Point(194, 185);
            lstSeccion.Margin = new Padding(3, 4, 3, 4);
            lstSeccion.Name = "lstSeccion";
            lstSeccion.Size = new Size(131, 24);
            lstSeccion.TabIndex = 7;
            // 
            // FrmRegistro
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(479, 372);
            Controls.Add(lstSeccion);
            Controls.Add(btnCancelar);
            Controls.Add(txtContraseña);
            Controls.Add(txtNombre);
            Controls.Add(btnAceptar);
            Controls.Add(lblModulo);
            Controls.Add(lblContraseña);
            Controls.Add(lblNombre);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FrmRegistro";
            Text = "Registro";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNombre;
        private Label lblContraseña;
        private Label lblModulo;
        private Button btnAceptar;
        private TextBox txtNombre;
        private TextBox txtContraseña;
        private Button btnCancelar;
        private ListBox lstSeccion;
    }
}
