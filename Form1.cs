using System.Net;
using System.IO;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.ComponentModel;

namespace ChatSimple
{
    public partial class Form1 : Form
    {
        private TcpClient cliente;
        private StreamReader reader;
        private StreamWriter writer;
        private TcpListener servidor;
        private bool esServidor = false;
        private List<StreamWriter> clientesConectados = new List<StreamWriter>();

        public Form1()
        {
            InitializeComponent();
        }

        private async void btnIniciarServidor_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show("¿Esta aplicacion es el Servidor?",
                "Sistema", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            try
            {
                if (respuesta == DialogResult.Yes)
                {
                    esServidor = true;
                    int port = int.Parse(txtPuerto.Text);
                    servidor = new TcpListener(IPAddress.Any, port);
                    servidor.Start();
                    string ip = getIP();
                    rtbHistorial.AppendText("Servidor iniciado en: " + ip + ":" + port + "\n");
                    _ = EsperarClientes();
                }
                else
                {
                    esServidor = false;
                    string ip = txtIP.Text;
                    int port = int.Parse(txtPuerto.Text);
                    cliente = new TcpClient();
                    rtbHistorial.AppendText("Conectando al servidor...\n");
                    await cliente.ConnectAsync(ip, port);
                    rtbHistorial.AppendText("Conectado\n");
                    ConfigurarStreams(cliente);
                    _ = RecibirMensajes(reader);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.ToString());
            }
        }

        private async Task EsperarClientes()
        {
            while (true)
            {
                TcpClient nuevoCliente = await servidor.AcceptTcpClientAsync();
                NetworkStream stream = nuevoCliente.GetStream();
                StreamReader r = new StreamReader(stream);
                StreamWriter w = new StreamWriter(stream) { AutoFlush = true };

                lock (clientesConectados)
                    clientesConectados.Add(w);

                rtbHistorial.Invoke((MethodInvoker)delegate
                {
                    rtbHistorial.AppendText("Nuevo cliente conectado!\n");
                });

                _ = RecibirMensajesServidor(r, w);
            }
        }

        private async Task RecibirMensajesServidor(StreamReader r, StreamWriter wCliente)
        {
            try
            {
                while (true)
                {
                    string mensaje = await r.ReadLineAsync();
                    if (mensaje == null) break;

                    rtbHistorial.Invoke((MethodInvoker)delegate
                    {
                        rtbHistorial.AppendText(mensaje + "\n");
                    });

                    BroadcastMensaje(mensaje, wCliente);
                }
            }
            catch
            {
                lock (clientesConectados)
                    clientesConectados.Remove(wCliente);

                rtbHistorial.Invoke((MethodInvoker)delegate
                {
                    rtbHistorial.AppendText("Un cliente se desconectó\n");
                });
            }
        }

        private void BroadcastMensaje(string mensaje, StreamWriter remitente)
        {
            lock (clientesConectados)
            {
                foreach (var w in clientesConectados)
                {
                    if (w != remitente)
                    {
                        try { w.WriteLine(mensaje); }
                        catch { }
                    }
                }
            }
        }

        private string getIP()
        {
            string hostName = Dns.GetHostName();
            string myIP = "";
            IPHostEntry host = Dns.GetHostEntry(hostName);
            foreach (IPAddress ip in host.AddressList)
            {
                if (ip.AddressFamily == AddressFamily.InterNetwork)
                {
                    myIP = ip.ToString();
                    break;
                }
            }
            return myIP;
        }

        private void ConfigurarStreams(TcpClient tc)
        {
            NetworkStream stream = tc.GetStream();
            reader = new StreamReader(stream);
            writer = new StreamWriter(stream) { AutoFlush = true };
        }

        private async Task RecibirMensajes(StreamReader r)
        {
            try
            {
                while (cliente != null && cliente.Connected)
                {
                    string mensajeRecibido = await r.ReadLineAsync();
                    if (mensajeRecibido != null)
                    {
                        rtbHistorial.Invoke((MethodInvoker)delegate
                        {
                            rtbHistorial.AppendText(mensajeRecibido + "\n");
                        });
                    }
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
                    string nombre = string.IsNullOrWhiteSpace(txtUsusario.Text) ? "Yo" : txtUsusario.Text;
                    string mensaje = nombre + ": " + txtMensaje.Text;

                    if (esServidor)
                    {
                        rtbHistorial.AppendText(mensaje + "\n");
                        BroadcastMensaje(mensaje, null);
                    }
                    else if (cliente != null && cliente.Connected)
                    {
                        await writer.WriteLineAsync(mensaje);
                        rtbHistorial.AppendText(mensaje + "\n");
                    }
                    else
                    {
                        MessageBox.Show("No estás conectado", "Sistema",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }

                    txtMensaje.Clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.ToString());
                }
            }
        }
    }
}

