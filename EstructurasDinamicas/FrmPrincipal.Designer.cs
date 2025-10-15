namespace EstructurasDinamicas
{
    partial class FrmPrincipal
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
            btnPilas = new Button();
            SuspendLayout();
            // 
            // btnPilas
            // 
            btnPilas.Location = new Point(37, 43);
            btnPilas.Name = "btnPilas";
            btnPilas.Size = new Size(167, 57);
            btnPilas.TabIndex = 0;
            btnPilas.Text = "Pilas";
            btnPilas.UseVisualStyleBackColor = true;
            btnPilas.Click += this.btnPilas_Click;
            // 
            // FrmPrincipal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(514, 537);
            Controls.Add(btnPilas);
            Name = "FrmPrincipal";
            Text = "EstructurasDinamicas";
            ResumeLayout(false);
        }

        #endregion

        private Button btnPilas;
    }
}
