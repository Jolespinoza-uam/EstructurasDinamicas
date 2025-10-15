namespace EstructurasDinamicas.Formulario
{
    partial class FrmPilas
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
            label1 = new Label();
            tbNumero = new TextBox();
            btnAgregar = new Button();
            lblPila = new Label();
            btnQuitar = new Button();
            btnMostrar = new Button();
            lblUltimo = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(39, 46);
            label1.Name = "label1";
            label1.Size = new Size(66, 20);
            label1.TabIndex = 0;
            label1.Text = "Número:";
            // 
            // tbNumero
            // 
            tbNumero.Location = new Point(123, 39);
            tbNumero.Name = "tbNumero";
            tbNumero.Size = new Size(188, 27);
            tbNumero.TabIndex = 1;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(336, 37);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(109, 48);
            btnAgregar.TabIndex = 2;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // lblPila
            // 
            lblPila.AutoSize = true;
            lblPila.Location = new Point(39, 115);
            lblPila.Name = "lblPila";
            lblPila.Size = new Size(71, 20);
            lblPila.TabIndex = 3;
            lblPila.Text = "Pila vacía";
            // 
            // btnQuitar
            // 
            btnQuitar.Location = new Point(336, 91);
            btnQuitar.Name = "btnQuitar";
            btnQuitar.Size = new Size(109, 44);
            btnQuitar.TabIndex = 4;
            btnQuitar.Text = "Quitar";
            btnQuitar.UseVisualStyleBackColor = true;
            btnQuitar.Click += btnQuitar_Click;
            // 
            // btnMostrar
            // 
            btnMostrar.Location = new Point(336, 141);
            btnMostrar.Name = "btnMostrar";
            btnMostrar.Size = new Size(109, 54);
            btnMostrar.TabIndex = 5;
            btnMostrar.Text = "Mostrar último";
            btnMostrar.UseVisualStyleBackColor = true;
            btnMostrar.Click += btnMostrar_Click;
            // 
            // lblUltimo
            // 
            lblUltimo.AutoSize = true;
            lblUltimo.Location = new Point(39, 175);
            lblUltimo.Name = "lblUltimo";
            lblUltimo.Size = new Size(0, 20);
            lblUltimo.TabIndex = 6;
            // 
            // FrmPilas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(517, 528);
            Controls.Add(lblUltimo);
            Controls.Add(btnMostrar);
            Controls.Add(btnQuitar);
            Controls.Add(lblPila);
            Controls.Add(btnAgregar);
            Controls.Add(tbNumero);
            Controls.Add(label1);
            Name = "FrmPilas";
            Text = "Pila enteros";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox tbNumero;
        private Button btnAgregar;
        private Label lblPila;
        private Button btnQuitar;
        private Button btnMostrar;
        private Label lblUltimo;
    }
}