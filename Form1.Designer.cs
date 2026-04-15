namespace ChatSimple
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
            label1 = new Label();
            txtIP = new TextBox();
            txtPuerto = new TextBox();
            label2 = new Label();
            btnIniciar = new Button();
            label3 = new Label();
            rtbHistorial = new RichTextBox();
            label4 = new Label();
            txtMensaje = new TextBox();
            btnEnviar = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(80, 25);
            label1.Name = "label1";
            label1.Size = new Size(17, 15);
            label1.TabIndex = 0;
            label1.Text = "Ip";
            // 
            // txtIP
            // 
            txtIP.Location = new Point(67, 52);
            txtIP.Name = "txtIP";
            txtIP.Size = new Size(172, 23);
            txtIP.TabIndex = 1;
            // 
            // txtPuerto
            // 
            txtPuerto.Location = new Point(280, 55);
            txtPuerto.Name = "txtPuerto";
            txtPuerto.Size = new Size(148, 23);
            txtPuerto.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(283, 27);
            label2.Name = "label2";
            label2.Size = new Size(49, 15);
            label2.TabIndex = 3;
            label2.Text = "PUERTO";
            // 
            // btnIniciar
            // 
            btnIniciar.Location = new Point(554, 44);
            btnIniciar.Name = "btnIniciar";
            btnIniciar.Size = new Size(105, 34);
            btnIniciar.TabIndex = 4;
            btnIniciar.Text = "Iniciar Servidor";
            btnIniciar.UseVisualStyleBackColor = true;
            btnIniciar.Click += btnIniciar_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(80, 99);
            label3.Name = "label3";
            label3.Size = new Size(56, 15);
            label3.TabIndex = 5;
            label3.Text = "Mensajes";
            // 
            // rtbHistorial
            // 
            rtbHistorial.Location = new Point(23, 117);
            rtbHistorial.Name = "rtbHistorial";
            rtbHistorial.Size = new Size(687, 198);
            rtbHistorial.TabIndex = 6;
            rtbHistorial.Text = "";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(23, 334);
            label4.Name = "label4";
            label4.Size = new Size(56, 15);
            label4.TabIndex = 7;
            label4.Text = "Mensajes";
            // 
            // txtMensaje
            // 
            txtMensaje.Location = new Point(23, 352);
            txtMensaje.Name = "txtMensaje";
            txtMensaje.Size = new Size(421, 23);
            txtMensaje.TabIndex = 8;
            // 
            // btnEnviar
            // 
            btnEnviar.Location = new Point(539, 352);
            btnEnviar.Name = "btnEnviar";
            btnEnviar.Size = new Size(75, 23);
            btnEnviar.TabIndex = 9;
            btnEnviar.Text = "Enviar";
            btnEnviar.UseVisualStyleBackColor = true;
            btnEnviar.Click += btnEnviar_Click_1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(741, 411);
            Controls.Add(btnEnviar);
            Controls.Add(txtMensaje);
            Controls.Add(label4);
            Controls.Add(rtbHistorial);
            Controls.Add(label3);
            Controls.Add(btnIniciar);
            Controls.Add(label2);
            Controls.Add(txtPuerto);
            Controls.Add(txtIP);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtIP;
        private TextBox txtPuerto;
        private Label label2;
        private Button btnIniciar;
        private Label label3;
        private RichTextBox rtbHistorial;
        private Label label4;
        private TextBox txtMensaje;
        private Button btnEnviar;
    }
}
