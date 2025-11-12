namespace pry_TabordaSp1
{
    partial class FrmIngreso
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
            label1 = new Label();
            lstModulo = new ListBox();
            SuspendLayout();
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblNombre.Location = new Point(105, 128);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(79, 25);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Nombre";
            // 
            // lblContraseña
            // 
            lblContraseña.AutoSize = true;
            lblContraseña.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblContraseña.Location = new Point(73, 187);
            lblContraseña.Name = "lblContraseña";
            lblContraseña.Size = new Size(113, 25);
            lblContraseña.TabIndex = 1;
            lblContraseña.Text = "Contraseña ";
            lblContraseña.Click += label2_Click;
            // 
            // lblModulo
            // 
            lblModulo.AutoSize = true;
            lblModulo.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblModulo.Location = new Point(105, 253);
            lblModulo.Name = "lblModulo";
            lblModulo.Size = new Size(76, 25);
            lblModulo.TabIndex = 2;
            lblModulo.Text = "Módulo";
            // 
            // btnAceptar
            // 
            btnAceptar.Location = new Point(410, 319);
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
            txtNombre.Location = new Point(218, 126);
            txtNombre.Margin = new Padding(3, 4, 3, 4);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(135, 27);
            txtNombre.TabIndex = 4;
            // 
            // txtContraseña
            // 
            txtContraseña.ForeColor = SystemColors.MenuHighlight;
            txtContraseña.Location = new Point(218, 188);
            txtContraseña.Margin = new Padding(3, 4, 3, 4);
            txtContraseña.Name = "txtContraseña";
            txtContraseña.PasswordChar = '*';
            txtContraseña.Size = new Size(135, 27);
            txtContraseña.TabIndex = 5;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(304, 319);
            btnCancelar.Margin = new Padding(3, 4, 3, 4);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(86, 31);
            btnCancelar.TabIndex = 6;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(174, 43);
            label1.Name = "label1";
            label1.Size = new Size(194, 31);
            label1.TabIndex = 8;
            label1.Text = "Ingrese los datos";
            // 
            // lstModulo
            // 
            lstModulo.FormattingEnabled = true;
            lstModulo.Items.AddRange(new object[] { "ADM", "VTA", "SIST", "COM" });
            lstModulo.Location = new Point(218, 254);
            lstModulo.Margin = new Padding(3, 4, 3, 4);
            lstModulo.Name = "lstModulo";
            lstModulo.Size = new Size(135, 24);
            lstModulo.TabIndex = 7;
            // 
            // FrmIngreso
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(549, 408);
            Controls.Add(label1);
            Controls.Add(lstModulo);
            Controls.Add(btnCancelar);
            Controls.Add(txtContraseña);
            Controls.Add(txtNombre);
            Controls.Add(btnAceptar);
            Controls.Add(lblModulo);
            Controls.Add(lblContraseña);
            Controls.Add(lblNombre);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FrmIngreso";
            Text = "Ingreso al sistema";
            Load += Form1_Load;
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
        private Label label1;
        private ListBox lstModulo;
    }
}
