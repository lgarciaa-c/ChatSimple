using System.Net;
using System.Net.Sockets;
using System.IO;
using System.Threading.Tasks;
using System.Net.Http.Json;
using System.Drawing.Imaging.Effects;


namespace ChatSimple
{
    public partial class Form1 : Form
    {
        private TcpClient cliente;
        private StreamReader reader;
        private StreamWriter writer;
        public Form1()
        {
            InitializeComponent();
        }



        private async void btnIniciar_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show("¿Esta aplicacion es el servidor?", "Sistema", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            try
            {
                if (respuesta == DialogResult.Yes)
                {
                    int port = int.Parse(txtPuerto.Text);
                    TcpListener server = new TcpListener(IPAddress.Any, port);
                    server.Start();
                    string ip = getIP();
                    rtbHistorial.AppendText("Servidor iniciado en la IP y puerto" + ip + ":" + port + "\n");

                    //ESPERAR A QUE UN CLIENTE SE CONECTE
                    cliente = await server.AcceptTcpClientAsync();
                    rtbHistorial.AppendText("Cliente conectado\n");

                    ConfigurarStreams();

                    _ = RecibirMensajes();

                }
                else
                {
                    string ip = txtIP.Text;
                    int port = int.Parse(txtPuerto.Text);

                    cliente = new TcpClient();
                    rtbHistorial.AppendText("Intentando conectar al servidor...\n");

                    await cliente.ConnectAsync(ip, port);
                    rtbHistorial.AppendText("Conectado al servidor\n");
                    ConfigurarStreams();

                    _ = RecibirMensajes();

                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al iniciar el servidor: " + ex.Message);
            }
        }

        private String getIP()
        {
            String hostname = Dns.GetHostName();
            string myIP = "";
            IPHostEntry hostEntry = Dns.GetHostEntry(hostname);

            foreach (IPAddress ip in hostEntry.AddressList)
            {
                if (ip.AddressFamily == AddressFamily.InterNetwork)
                {
                    myIP = ip.ToString();
                    break;
                }
            }
            return myIP;
        }

        private void ConfigurarStreams()
        {
            NetworkStream stream = cliente.GetStream();
            reader = new StreamReader(stream);
            writer = new StreamWriter(stream) { AutoFlush = true };
        }

        private async Task RecibirMensajes()
        {
            try
            {
                while (cliente != null && cliente.Connected)
                {
                    string mensajeRecibido = await reader.ReadLineAsync();
                    if (mensajeRecibido != null)
                    {
                        rtbHistorial.Invoke((MethodInvoker)delegate
                        { rtbHistorial.AppendText("Extraño " + mensajeRecibido + "\n"); });
                    }

                }
            }
            catch (Exception)
            {
                rtbHistorial.Invoke((MethodInvoker)delegate
                { rtbHistorial.AppendText("Cliente desconectado\n"); });
            }
        }

        private async void btnEnviar_Click(object sender, EventArgs e)
        {
        
        }

        private async void btnEnviar_Click_1(object sender, EventArgs e)
        {
            if (cliente != null && cliente.Connected && !String.IsNullOrWhiteSpace(txtMensaje.Text))
            {

                try
                {
                    String mensaje = txtMensaje.Text;
                    await writer.WriteLineAsync(mensaje);

                    rtbHistorial.AppendText("Yo: " + mensaje + "\n");
                    txtMensaje.Clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error" + ex.ToString());
                }

            }
            else
            {
                MessageBox.Show("No hay clientes conectados", "Sistema", MessageBoxButtons.OK);
            }
        }
    }
}
