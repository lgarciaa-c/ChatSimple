using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ChatSimple
{
    public partial class FrmMenu : Form
    {
        public FrmMenu()
        {
            InitializeComponent();
        }

        private void chatServidorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmChatServidor frmChatServidor = new FrmChatServidor();
            frmChatServidor.Show();
        }

        private void chatClienteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmCliente frmCliente = new FrmCliente();
            frmCliente.Show();
        }
    }
}
