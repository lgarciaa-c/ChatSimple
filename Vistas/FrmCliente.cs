using System.Net.Sockets;
using System.IO;
using System.Threading.Tasks;

namespace ChatSimple
{
    public partial class FrmCliente : Form
    {
        private TcpClient cliente;
        private StreamReader reader;
        private StreamWriter writer;
        private string nombreUsuario = "";

        public FrmCliente()
        {
            InitializeComponent();
        }

        private async void btnConectar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                MessageBox.Show("Tienes que poner un nombre de usuario primero.", "Sistema",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                nombreUsuario = txtUsuario.Text;
                string ip = txtIP.Text;
                int port = int.Parse(txtPuerto.Text);

                cliente = new TcpClient();
                await cliente.ConnectAsync(ip, port);

                NetworkStream stream = cliente.GetStream();
                reader = new StreamReader(stream);
                writer = new StreamWriter(stream) { AutoFlush = true };

                _ = recibirMensajes();

                await Task.Delay(100);
                await writer.WriteLineAsync("NOMBRE:" + nombreUsuario);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.ToString());
            }
        }

        private async Task recibirMensajes()
        {
            try
            {
                while (cliente != null && cliente.Connected)
                {
                    string mensajeRecibido = await reader.ReadLineAsync();
                    if (mensajeRecibido == null) break;

                    rtbHistorial.Invoke((MethodInvoker)delegate
                    {
                        if (mensajeRecibido.Contains("] " + nombreUsuario + ":"))
                        {
                            string mensajeConTu = mensajeRecibido.Replace("] " + nombreUsuario + ":", "] Tú:");
                            rtbHistorial.AppendText(mensajeConTu + "\n");
                        }
                        else
                        {
                            rtbHistorial.AppendText(mensajeRecibido + "\n");
                        }
                    });
                }
            }
            catch
            {
                rtbHistorial.Invoke((MethodInvoker)delegate
                {
                    rtbHistorial.AppendText("Desconectado del servidor\n");
                });
            }
        }

        private async void btnEnviar_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtMensaje.Text))
            {
                try
                {
                    string texto = txtMensaje.Text;
                    string mensajeEnviar = nombreUsuario + ": " + texto;

                    if (cliente != null && cliente.Connected)
                    {
                        await writer.WriteLineAsync(mensajeEnviar);
                        txtMensaje.Clear();
                    }
                    else
                    {
                        MessageBox.Show("No estás conectado", "Sistema",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.ToString());
                }
            }
        }
    }
}