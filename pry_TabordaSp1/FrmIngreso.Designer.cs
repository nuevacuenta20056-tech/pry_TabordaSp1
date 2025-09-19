namespace pry_TabordaSp1
{
    partial class Form1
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
            listBox1 = new ListBox();
            SuspendLayout();
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNombre.Location = new Point(49, 86);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(64, 20);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Nombre";
            // 
            // lblContraseña
            // 
            lblContraseña.AutoSize = true;
            lblContraseña.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblContraseña.Location = new Point(49, 138);
            lblContraseña.Name = "lblContraseña";
            lblContraseña.Size = new Size(87, 20);
            lblContraseña.TabIndex = 1;
            lblContraseña.Text = "Contraseña ";
            lblContraseña.Click += label2_Click;
            // 
            // lblModulo
            // 
            lblModulo.AutoSize = true;
            lblModulo.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblModulo.Location = new Point(64, 211);
            lblModulo.Name = "lblModulo";
            lblModulo.Size = new Size(61, 20);
            lblModulo.TabIndex = 2;
            lblModulo.Text = "Modulo";
            // 
            // btnAceptar
            // 
            btnAceptar.Location = new Point(314, 90);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(75, 23);
            btnAceptar.TabIndex = 3;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = true;
            btnAceptar.Click += btnAceptar_Click;
            // 
            // txtNombre
            // 
            txtNombre.BackColor = SystemColors.ControlLightLight;
            txtNombre.ForeColor = SystemColors.MenuHighlight;
            txtNombre.Location = new Point(156, 86);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(119, 23);
            txtNombre.TabIndex = 4;
            // 
            // txtContraseña
            // 
            txtContraseña.ForeColor = SystemColors.MenuHighlight;
            txtContraseña.Location = new Point(156, 138);
            txtContraseña.Name = "txtContraseña";
            txtContraseña.Size = new Size(119, 23);
            txtContraseña.TabIndex = 5;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(314, 138);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(75, 23);
            btnCancelar.TabIndex = 6;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 15;
            listBox1.Items.AddRange(new object[] { "ADM", "VTA", "SIST", "COM" });
            listBox1.Location = new Point(142, 211);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(108, 19);
            listBox1.TabIndex = 7;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(536, 279);
            Controls.Add(listBox1);
            Controls.Add(btnCancelar);
            Controls.Add(txtContraseña);
            Controls.Add(txtNombre);
            Controls.Add(btnAceptar);
            Controls.Add(lblModulo);
            Controls.Add(lblContraseña);
            Controls.Add(lblNombre);
            Name = "Form1";
            Text = "FrmIngreso";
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
        private ListBox listBox1;
    }
}
