namespace SistemaVentas
{
    partial class Form2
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
            labelTitulo = new Label();
            label1 = new Label();
            label2 = new Label();
            textUsuario = new TextBox();
            textClave = new TextBox();
            buttonIngresar = new Button();
            SuspendLayout();
            // 
            // labelTitulo
            // 
            labelTitulo.AutoSize = true;
            labelTitulo.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTitulo.Location = new Point(12, 9);
            labelTitulo.Name = "labelTitulo";
            labelTitulo.Size = new Size(248, 30);
            labelTitulo.TabIndex = 0;
            labelTitulo.Text = "CAJAMARCALAC E.I.R.L";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 52);
            label1.Name = "label1";
            label1.Size = new Size(77, 21);
            label1.TabIndex = 1;
            label1.Text = "Usuario: ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(12, 97);
            label2.Name = "label2";
            label2.Size = new Size(104, 21);
            label2.TabIndex = 2;
            label2.Text = "Contraseña: ";
            // 
            // textUsuario
            // 
            textUsuario.Location = new Point(122, 50);
            textUsuario.Name = "textUsuario";
            textUsuario.Size = new Size(126, 23);
            textUsuario.TabIndex = 3;
            // 
            // textClave
            // 
            textClave.Location = new Point(122, 95);
            textClave.Name = "textClave";
            textClave.Size = new Size(126, 23);
            textClave.TabIndex = 4;
            textClave.UseSystemPasswordChar = true;
            // 
            // buttonIngresar
            // 
            buttonIngresar.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonIngresar.Location = new Point(94, 153);
            buttonIngresar.Name = "buttonIngresar";
            buttonIngresar.Size = new Size(75, 34);
            buttonIngresar.TabIndex = 5;
            buttonIngresar.Text = "Ingresar";
            buttonIngresar.UseVisualStyleBackColor = true;
            buttonIngresar.Click += buttonIngresar_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(288, 256);
            Controls.Add(buttonIngresar);
            Controls.Add(textClave);
            Controls.Add(textUsuario);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(labelTitulo);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form2";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Inicio de Sesión";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelTitulo;
        private Label label1;
        private Label label2;
        private TextBox textUsuario;
        private TextBox textClave;
        private Button buttonIngresar;
    }
}