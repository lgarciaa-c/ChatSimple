namespace ChatSimple
{
    partial class FrmChatServidor
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            labelUsuario = new Label();
            txtUsuario = new TextBox();
            label1 = new Label();
            txtPuerto = new TextBox();
            btnIniciarServidor = new Button();
            label2 = new Label();
            rtbHistorial = new RichTextBox();
            label3 = new Label();
            txtMensaje = new TextBox();
            btnEnviar = new Button();
            label4 = new Label();
            SuspendLayout();
            // 
            // labelUsuario
            // 
            labelUsuario.AutoSize = true;
            labelUsuario.Font = new Font("Impact", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelUsuario.Location = new Point(35, 62);
            labelUsuario.Margin = new Padding(2, 0, 2, 0);
            labelUsuario.Name = "labelUsuario";
            labelUsuario.Size = new Size(60, 20);
            labelUsuario.TabIndex = 0;
            labelUsuario.Text = "Usuario";
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(11, 84);
            txtUsuario.Margin = new Padding(2);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(110, 23);
            txtUsuario.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Impact", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(154, 62);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(52, 20);
            label1.TabIndex = 2;
            label1.Text = "Puerto";
            // 
            // txtPuerto
            // 
            txtPuerto.Location = new Point(140, 84);
            txtPuerto.Margin = new Padding(2);
            txtPuerto.Name = "txtPuerto";
            txtPuerto.Size = new Size(79, 23);
            txtPuerto.TabIndex = 3;
            // 
            // btnIniciarServidor
            // 
            btnIniciarServidor.BackColor = Color.FromArgb(192, 255, 192);
            btnIniciarServidor.Font = new Font("Impact", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnIniciarServidor.Location = new Point(241, 73);
            btnIniciarServidor.Margin = new Padding(2);
            btnIniciarServidor.Name = "btnIniciarServidor";
            btnIniciarServidor.Size = new Size(146, 38);
            btnIniciarServidor.TabIndex = 4;
            btnIniciarServidor.Text = "Iniciar Servidor";
            btnIniciarServidor.UseVisualStyleBackColor = false;
            btnIniciarServidor.Click += btnIniciarServidor_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Impact", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(11, 109);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(72, 20);
            label2.TabIndex = 5;
            label2.Text = "Mensajes";
            // 
            // rtbHistorial
            // 
            rtbHistorial.Location = new Point(11, 131);
            rtbHistorial.Margin = new Padding(2);
            rtbHistorial.Name = "rtbHistorial";
            rtbHistorial.ReadOnly = true;
            rtbHistorial.Size = new Size(376, 170);
            rtbHistorial.TabIndex = 6;
            rtbHistorial.Text = "";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Impact", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(11, 303);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(108, 20);
            label3.TabIndex = 7;
            label3.Text = "Enviar Mensaje";
            // 
            // txtMensaje
            // 
            txtMensaje.Location = new Point(11, 325);
            txtMensaje.Margin = new Padding(2);
            txtMensaje.Name = "txtMensaje";
            txtMensaje.Size = new Size(282, 23);
            txtMensaje.TabIndex = 8;
            // 
            // btnEnviar
            // 
            btnEnviar.BackColor = Color.FromArgb(192, 255, 192);
            btnEnviar.Font = new Font("Impact", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnEnviar.Location = new Point(309, 314);
            btnEnviar.Margin = new Padding(2);
            btnEnviar.Name = "btnEnviar";
            btnEnviar.Size = new Size(96, 34);
            btnEnviar.TabIndex = 9;
            btnEnviar.Text = "Enviar";
            btnEnviar.UseVisualStyleBackColor = false;
            btnEnviar.Click += btnEnviar_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Palatino Linotype", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.Location = new Point(92, 21);
            label4.Name = "label4";
            label4.Size = new Size(210, 32);
            label4.TabIndex = 10;
            label4.Text = "CHAT SERVIDOR";
            // 
            // FrmChatServidor
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Cyan;
            ClientSize = new Size(416, 357);
            Controls.Add(label4);
            Controls.Add(labelUsuario);
            Controls.Add(txtUsuario);
            Controls.Add(label1);
            Controls.Add(txtPuerto);
            Controls.Add(btnIniciarServidor);
            Controls.Add(label2);
            Controls.Add(rtbHistorial);
            Controls.Add(label3);
            Controls.Add(txtMensaje);
            Controls.Add(btnEnviar);
            Margin = new Padding(2);
            Name = "FrmChatServidor";
            Text = "Chat Servidor";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label labelUsuario;
        private TextBox txtUsuario;
        private Label label1;
        private TextBox txtPuerto;
        private Button btnIniciarServidor;
        private Label label2;
        private RichTextBox rtbHistorial;
        private Label label3;
        private TextBox txtMensaje;
        private Button btnEnviar;
        private Label label4;
    }
}