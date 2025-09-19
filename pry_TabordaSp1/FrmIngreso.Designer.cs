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
            label3 = new Label();
            btnAceptar = new Button();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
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
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(64, 211);
            label3.Name = "label3";
            label3.Size = new Size(61, 20);
            label3.TabIndex = 2;
            label3.Text = "Modulo";
            // 
            // btnAceptar
            // 
            btnAceptar.Location = new Point(314, 90);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(75, 23);
            btnAceptar.TabIndex = 3;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = true;
            // 
            // textBox1
            // 
            textBox1.BackColor = SystemColors.ControlLightLight;
            textBox1.ForeColor = SystemColors.MenuHighlight;
            textBox1.Location = new Point(156, 86);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(119, 23);
            textBox1.TabIndex = 4;
            // 
            // textBox2
            // 
            textBox2.ForeColor = SystemColors.MenuHighlight;
            textBox2.Location = new Point(156, 138);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(119, 23);
            textBox2.TabIndex = 5;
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
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(btnAceptar);
            Controls.Add(label3);
            Controls.Add(lblContraseña);
            Controls.Add(lblNombre);
            Name = "Form1";
            Text = "FrmRegistro";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNombre;
        private Label lblContraseña;
        private Label label3;
        private Button btnAceptar;
        private TextBox textBox1;
        private TextBox textBox2;
        private Button btnCancelar;
        private ListBox listBox1;
    }
}
