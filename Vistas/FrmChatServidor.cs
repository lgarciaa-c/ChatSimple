using System.Net;
using System.Net.Sockets;
using System.IO;
using System.Threading.Tasks;
using System.Data;
using ChatSimple.Clases;

namespace ChatSimple
{
    public partial class FrmChatServidor : Form
    {
        private TcpListener servidor;
        private List<StreamWriter> clientesConectados = new List<StreamWriter>();
        private Datos datos = new Datos();

        public FrmChatServidor()
        {
            InitializeComponent();
        }

        private async void btnIniciarServidor_Click(object sender, EventArgs e)
        {
            try
            {
                int port = int.Parse(txtPuerto.Text);
                servidor = new TcpListener(IPAddress.Any, port);
                servidor.Server.SetSocketOption(System.Net.Sockets.SocketOptionLevel.Socket, System.Net.Sockets.SocketOptionName.ReuseAddress, true);
                servidor.Start();
                string ip = getIP();
                btnIniciarServidor.Enabled = false;
                rtbHistorial.AppendText("Servidor iniciado en: " + ip + ":" + port + "\n");
                cargarHistorial();
                _ = esperarClientes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.ToString());
            }
        }

        private void cargarHistorial()
        {
            try
            {
                DataSet ds = datos.ejecutarComando("SELECT usuario, mensaje, timestamp FROM historico ORDER BY timestamp ASC");
                if (ds != null && ds.Tables.Count > 0)
                {
                    foreach (DataRow row in ds.Tables[0].Rows)
                    {
                        string usuario = row["usuario"].ToString();
                        string mensaje = row["mensaje"].ToString();
                        DateTime fecha = Convert.ToDateTime(row["timestamp"]);
                        string fechaFormato = fecha.ToString("yyyy-MM-dd HH:mm:ss");
                        rtbHistorial.AppendText("[" + fechaFormato + "] " + usuario + ": " + mensaje + "\n");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cargando historial: " + ex.Message);
            }
        }

        private async Task esperarClientes()
        {
            while (true)
            {
                TcpClient nuevoCliente = await servidor.AcceptTcpClientAsync();
                NetworkStream stream = nuevoCliente.GetStream();
                StreamReader r = new StreamReader(stream);
                StreamWriter w = new StreamWriter(stream) { AutoFlush = true };

                clientesConectados.Add(w);
                _ = recibirMensajesServidor(r, w);
            }
        }

        private async Task recibirMensajesServidor(StreamReader r, StreamWriter wCliente)
        {
            string nombreCliente = "";
            try
            {
                string primerMensaje = await r.ReadLineAsync();
                if (primerMensaje != null && primerMensaje.StartsWith("NOMBRE:"))
                {
                    nombreCliente = primerMensaje.Substring(7);

                    await Task.Delay(300);

                    DataSet ds = datos.ejecutarComando("SELECT usuario, mensaje, timestamp FROM historico ORDER BY timestamp ASC");
                    if (ds != null && ds.Tables.Count > 0)
                    {
                        foreach (DataRow row in ds.Tables[0].Rows)
                        {
                            string usuario = row["usuario"].ToString();
                            string mensaje = row["mensaje"].ToString();
                            DateTime fecha = Convert.ToDateTime(row["timestamp"]);
                            string fechaFormato = fecha.ToString("yyyy-MM-dd HH:mm:ss");
                            string linea = "[" + fechaFormato + "] " + usuario + ": " + mensaje;
                            wCliente.WriteLine(linea);
                        }
                    }

                    string ahora = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    string entro = "[" + ahora + "] " + nombreCliente + " se unió al chat";

                    datos.ejecutarcomando("INSERT INTO historico (usuario, mensaje, timestamp) VALUES ('Sistema', '" + nombreCliente + " se unió al chat', '" + ahora + "')");

                    rtbHistorial.Invoke((MethodInvoker)delegate
                    {
                        rtbHistorial.AppendText(entro + "\n");
                    });

                    broadcastMensaje(entro, wCliente);
                }

                while (true)
                {
                    string mensaje = await r.ReadLineAsync();
                    if (mensaje == null) break;

                    string ts = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    string[] partes = mensaje.Split(':', 2);
                    string usuario = partes.Length > 1 ? partes[0].Trim() : nombreCliente;
                    string texto = partes.Length > 1 ? partes[1].Trim() : mensaje;

                    string lineaMostrar = "[" + ts + "] " + usuario + ": " + texto;

                    datos.ejecutarcomando("INSERT INTO historico (usuario, mensaje, timestamp) VALUES ('" + usuario + "', '" + texto.Replace("'", "\\'") + "', '" + ts + "')");

                    rtbHistorial.Invoke((MethodInvoker)delegate
                    {
                        rtbHistorial.AppendText(lineaMostrar + "\n");
                    });

                    broadcastMensaje(lineaMostrar, wCliente);
                }
            }
            catch
            {
                clientesConectados.Remove(wCliente);

                string ts = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                string desconexion = "[" + ts + "] " + nombreCliente + " se desconectó";

                rtbHistorial.Invoke((MethodInvoker)delegate
                {
                    rtbHistorial.AppendText(desconexion + "\n");
                });
            }
        }

        private void broadcastMensaje(string mensaje, StreamWriter remitente)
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

        private async void btnEnviar_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtMensaje.Text) && !string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                try
                {
                    string usuario = txtUsuario.Text;
                    string texto = txtMensaje.Text;
                    string ts = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    string mensaje = "[" + ts + "] " + usuario + ": " + texto;

                    datos.ejecutarcomando("INSERT INTO historico (usuario, mensaje, timestamp) VALUES ('" + usuario + "', '" + texto.Replace("'", "\\'") + "', '" + ts + "')");

                    rtbHistorial.AppendText(mensaje + "\n");
                    broadcastMensaje(mensaje, null);
                    txtMensaje.Clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.ToString());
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
                if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                {
                    myIP = ip.ToString();
                    break;
                }
            }
            return myIP;
        }
    }
}