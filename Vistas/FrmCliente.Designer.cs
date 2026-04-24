namespace ChatSimple
{
    partial class FrmCliente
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
            label5 = new Label();
            txtUsuario = new TextBox();
            labelIP = new Label();
            txtIP = new TextBox();
            labelPuerto = new Label();
            txtPuerto = new TextBox();
            btnConectar = new Button();
            label3 = new Label();
            rtbHistorial = new RichTextBox();
            label4 = new Label();
            txtMensaje = new TextBox();
            btnEnviar = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Impact", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(36, 62);
            label5.Margin = new Padding(2, 0, 2, 0);
            label5.Name = "label5";
            label5.Size = new Size(60, 20);
            label5.TabIndex = 0;
            label5.Text = "Usuario";
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(11, 84);
            txtUsuario.Margin = new Padding(2);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(110, 23);
            txtUsuario.TabIndex = 1;
            // 
            // labelIP
            // 
            labelIP.AutoSize = true;
            labelIP.Font = new Font("Impact", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelIP.Location = new Point(171, 62);
            labelIP.Margin = new Padding(2, 0, 2, 0);
            labelIP.Name = "labelIP";
            labelIP.Size = new Size(22, 20);
            labelIP.TabIndex = 2;
            labelIP.Text = "IP";
            // 
            // txtIP
            // 
            txtIP.Location = new Point(130, 84);
            txtIP.Margin = new Padding(2);
            txtIP.Name = "txtIP";
            txtIP.Size = new Size(110, 23);
            txtIP.TabIndex = 3;
            // 
            // labelPuerto
            // 
            labelPuerto.AutoSize = true;
            labelPuerto.Font = new Font("Impact", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelPuerto.Location = new Point(253, 62);
            labelPuerto.Margin = new Padding(2, 0, 2, 0);
            labelPuerto.Name = "labelPuerto";
            labelPuerto.Size = new Size(52, 20);
            labelPuerto.TabIndex = 4;
            labelPuerto.Text = "Puerto";
            // 
            // txtPuerto
            // 
            txtPuerto.Location = new Point(253, 84);
            txtPuerto.Margin = new Padding(2);
            txtPuerto.Name = "txtPuerto";
            txtPuerto.Size = new Size(55, 23);
            txtPuerto.TabIndex = 5;
            // 
            // btnConectar
            // 
            btnConectar.BackColor = Color.FromArgb(192, 255, 255);
            btnConectar.Font = new Font("Impact", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnConectar.Location = new Point(315, 76);
            btnConectar.Margin = new Padding(2);
            btnConectar.Name = "btnConectar";
            btnConectar.Size = new Size(90, 33);
            btnConectar.TabIndex = 6;
            btnConectar.Text = "Conectar";
            btnConectar.UseVisualStyleBackColor = false;
            btnConectar.Click += btnConectar_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Impact", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(10, 118);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(72, 20);
            label3.TabIndex = 7;
            label3.Text = "Mensajes";
            // 
            // rtbHistorial
            // 
            rtbHistorial.Location = new Point(10, 140);
            rtbHistorial.Margin = new Padding(2);
            rtbHistorial.Name = "rtbHistorial";
            rtbHistorial.ReadOnly = true;
            rtbHistorial.Size = new Size(394, 170);
            rtbHistorial.TabIndex = 8;
            rtbHistorial.Text = "";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Impact", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(13, 312);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(108, 20);
            label4.TabIndex = 9;
            label4.Text = "Enviar Mensaje";
            // 
            // txtMensaje
            // 
            txtMensaje.Enabled = false;
            txtMensaje.Location = new Point(10, 347);
            txtMensaje.Margin = new Padding(2);
            txtMensaje.Name = "txtMensaje";
            txtMensaje.Size = new Size(282, 23);
            txtMensaje.TabIndex = 10;
            // 
            // btnEnviar
            // 
            btnEnviar.BackColor = Color.FromArgb(128, 255, 255);
            btnEnviar.Enabled = false;
            btnEnviar.Font = new Font("Impact", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnEnviar.Location = new Point(315, 338);
            btnEnviar.Margin = new Padding(2);
            btnEnviar.Name = "btnEnviar";
            btnEnviar.Size = new Size(78, 35);
            btnEnviar.TabIndex = 11;
            btnEnviar.Text = "Enviar";
            btnEnviar.UseVisualStyleBackColor = false;
            btnEnviar.Click += btnEnviar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft JhengHei", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(116, 19);
            label1.Name = "label1";
            label1.Size = new Size(159, 26);
            label1.TabIndex = 12;
            label1.Text = "CHAT CLIENTE";
            // 
            // FrmCliente
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Lime;
            ClientSize = new Size(416, 381);
            Controls.Add(label1);
            Controls.Add(label5);
            Controls.Add(txtUsuario);
            Controls.Add(labelIP);
            Controls.Add(txtIP);
            Controls.Add(labelPuerto);
            Controls.Add(txtPuerto);
            Controls.Add(btnConectar);
            Controls.Add(label3);
            Controls.Add(rtbHistorial);
            Controls.Add(label4);
            Controls.Add(txtMensaje);
            Controls.Add(btnEnviar);
            Margin = new Padding(2);
            Name = "FrmCliente";
            Text = "Chat Cliente";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label label5;
        private TextBox txtUsuario;
        private Label labelIP;
        private TextBox txtIP;
        private Label labelPuerto;
        private TextBox txtPuerto;
        private Button btnConectar;
        private Label label3;
        private RichTextBox rtbHistorial;
        private Label label4;
        private TextBox txtMensaje;
        private Button btnEnviar;
        private Label label1;
    }
}