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
            txtIP = new TextBox();
            label1 = new Label();
            label2 = new Label();
            txtPuerto = new TextBox();
            btnIniciarServidor = new Button();
            rtbHistorial = new RichTextBox();
            label3 = new Label();
            txtMensaje = new TextBox();
            label4 = new Label();
            btnEnviar = new Button();
            txtUsusario = new TextBox();
            label5 = new Label();
            SuspendLayout();
            // 
            // txtIP
            // 
            txtIP.Location = new Point(11, 73);
            txtIP.Margin = new Padding(2);
            txtIP.Name = "txtIP";
            txtIP.Size = new Size(149, 23);
            txtIP.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, 47);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(17, 15);
            label1.TabIndex = 1;
            label1.Text = "IP";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(177, 47);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(42, 15);
            label2.TabIndex = 3;
            label2.Text = "Puerto";
            // 
            // txtPuerto
            // 
            txtPuerto.Location = new Point(177, 73);
            txtPuerto.Margin = new Padding(2);
            txtPuerto.Name = "txtPuerto";
            txtPuerto.Size = new Size(68, 23);
            txtPuerto.TabIndex = 2;
            // 
            // btnIniciarServidor
            // 
            btnIniciarServidor.Location = new Point(272, 73);
            btnIniciarServidor.Margin = new Padding(2);
            btnIniciarServidor.Name = "btnIniciarServidor";
            btnIniciarServidor.Size = new Size(119, 25);
            btnIniciarServidor.TabIndex = 4;
            btnIniciarServidor.Text = "Iniciar ";
            btnIniciarServidor.UseVisualStyleBackColor = true;
            btnIniciarServidor.Click += btnIniciarServidor_Click;
            // 
            // rtbHistorial
            // 
            rtbHistorial.Location = new Point(20, 133);
            rtbHistorial.Margin = new Padding(2);
            rtbHistorial.Name = "rtbHistorial";
            rtbHistorial.Size = new Size(376, 143);
            rtbHistorial.TabIndex = 5;
            rtbHistorial.Text = "";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(20, 107);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(56, 15);
            label3.TabIndex = 6;
            label3.Text = "Mensajes";
            // 
            // txtMensaje
            // 
            txtMensaje.Location = new Point(15, 295);
            txtMensaje.Margin = new Padding(2);
            txtMensaje.Name = "txtMensaje";
            txtMensaje.Size = new Size(282, 23);
            txtMensaje.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(20, 278);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(51, 15);
            label4.TabIndex = 8;
            label4.Text = "Mensaje";
            // 
            // btnEnviar
            // 
            btnEnviar.Location = new Point(313, 293);
            btnEnviar.Margin = new Padding(2);
            btnEnviar.Name = "btnEnviar";
            btnEnviar.Size = new Size(78, 25);
            btnEnviar.TabIndex = 9;
            btnEnviar.Text = "Enviar";
            btnEnviar.UseVisualStyleBackColor = true;
            btnEnviar.Click += btnEnviar_Click;
            // 
            // txtUsusario
            // 
            txtUsusario.Location = new Point(117, 12);
            txtUsusario.Name = "txtUsusario";
            txtUsusario.Size = new Size(115, 23);
            txtUsusario.TabIndex = 12;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(24, 12);
            label5.Name = "label5";
            label5.Size = new Size(47, 15);
            label5.TabIndex = 13;
            label5.Text = "Usuario";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(416, 341);
            Controls.Add(label5);
            Controls.Add(txtUsusario);
            Controls.Add(btnEnviar);
            Controls.Add(label4);
            Controls.Add(txtMensaje);
            Controls.Add(label3);
            Controls.Add(rtbHistorial);
            Controls.Add(btnIniciarServidor);
            Controls.Add(label2);
            Controls.Add(txtPuerto);
            Controls.Add(label1);
            Controls.Add(txtIP);
            Margin = new Padding(2);
            Name = "Form1";
            Text = "Chat Simple";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtIP;
        private Label label1;
        private Label label2;
        private TextBox txtPuerto;
        private Button btnIniciarServidor;
        private RichTextBox rtbHistorial;
        private Label label3;
        private TextBox txtMensaje;
        private Label label4;
        private Button btnEnviar;
        private TextBox txtUsusario;
        private Label label5;
    }
}
