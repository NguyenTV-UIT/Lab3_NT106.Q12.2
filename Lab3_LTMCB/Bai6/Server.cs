using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai6
{
    public partial class Server : Form
    {
        public Server()
        {
            InitializeComponent();
        }

        private List<Socket> clientSockets = new List<Socket>();
        private readonly object lockObj = new object();
        private Socket listenerSocket;
        private volatile bool isRunning;

        private void AddLog(string logMessage)
        {
            if (listViewChat.InvokeRequired)
            {
                listViewChat.Invoke(new Action<string>(AddLog), logMessage);
            }
            else
            {
                listViewChat.Items.Add(logMessage);
            }
        }

        void StartServer()
        {
            listenerSocket = new Socket(
                AddressFamily.InterNetwork,
                SocketType.Stream,
                ProtocolType.Tcp
            );
            IPEndPoint ipepServer = new IPEndPoint(IPAddress.Any, 8080);

            try
            {
                listenerSocket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
                listenerSocket.Bind(ipepServer);
                listenerSocket.Listen(10);
                isRunning = true;

                AddLog("Server đang lắng nghe trên cổng 8080...");

                while (isRunning)
                {
                    Socket clientSocket = listenerSocket.Accept();
                    lock (lockObj)
                    {
                        clientSockets.Add(clientSocket);
                    }

                    Thread clientThread = new Thread(() => HandleClient(clientSocket));
                    clientThread.IsBackground = true;
                    clientThread.Start();
                }
            }
            catch (SocketException ex)
            {
                if (!isRunning)
                {
                    AddLog("Server đã dừng.");
                }
                else
                {
                    AddLog("Lỗi Socket: " + ex.Message);
                }
            }
            catch (Exception ex)
            {
                AddLog("Lỗi Server: " + ex.Message);
            }
        }


        void HandleClient(Socket clientSocket)
        {
            StringBuilder messageBuilder = new StringBuilder();
            byte[] buffer = new byte[2048];
            int bytesReceived;

            string username = "Unknown"; // mặc định

            try
            {
                while ((bytesReceived = clientSocket.Receive(buffer)) > 0)
                {
                    messageBuilder.Append(Encoding.UTF8.GetString(buffer, 0, bytesReceived));

                    while (messageBuilder.ToString().Contains("\n"))
                    {
                        int newlineIndex = messageBuilder.ToString().IndexOf('\n');
                        string completeMessage = messageBuilder.ToString(0, newlineIndex);
                        messageBuilder.Remove(0, newlineIndex + 1);

                        if (!string.IsNullOrEmpty(completeMessage))
                        {
                            completeMessage = completeMessage.Trim();

                            // Nếu client gửi USER:username thì lưu lại
                            if (completeMessage.StartsWith("USER:"))
                            {
                                username = completeMessage.Substring(5).Trim();
                                AddLog($"Client {clientSocket.RemoteEndPoint} đăng nhập với tên: {username}");
                            }
                            else
                            {
                                // Tin nhắn chat bình thường
                                string messageToBroadcast = $"{username}: {completeMessage}";
                                AddLog(messageToBroadcast);

                                BroadcastMessage(messageToBroadcast, clientSocket);
                            }
                        }
                    }
                }
                AddLog("Client " + clientSocket.RemoteEndPoint.ToString() + " đã ngắt kết nối.");
            }
            catch (SocketException)
            {
                AddLog("Client " + clientSocket.RemoteEndPoint.ToString() + " đã ngắt kết nối đột ngột.");
            }
            catch (Exception ex)
            {
                AddLog("Lỗi xử lý client: " + ex.Message);
            }
            finally
            {
                lock (lockObj)
                {
                    clientSockets.Remove(clientSocket);
                }
                clientSocket?.Shutdown(SocketShutdown.Both);
                clientSocket?.Close();
            }
        }


        void BroadcastMessage(string message, Socket excludeClient)
        {
            byte[] data = Encoding.UTF8.GetBytes(message + "\n");

            lock (lockObj)
            {
                foreach (Socket client in clientSockets)
                {
                    if (client != excludeClient && client.Connected)
                    {
                        try
                        {
                            client.Send(data);
                        }
                        catch (Exception ex)
                        {
                            AddLog("Lỗi gửi tin tới " + client.RemoteEndPoint + ": " + ex.Message);
                        }
                    }
                }
            }
        }

        private void btn_startsv_Click(object sender, EventArgs e)
        {
            Thread serverThread = new Thread(StartServer);
            serverThread.IsBackground = true;
            serverThread.Start();

            btn_startsv.Enabled = false;
        }


        private void btn_stop_Click(object sender, EventArgs e)
        {
            if (isRunning)
            {
                isRunning = false;

                lock (lockObj)
                {
                    foreach (Socket client in clientSockets)
                    {
                        client.Shutdown(SocketShutdown.Both);
                        client.Close();
                    }
                    clientSockets.Clear();
                }

                listenerSocket?.Close();

                btn_startsv.Enabled = true;

            }
        }

        private void Server_FormClosing(object sender, FormClosingEventArgs e)
        {
            btn_stop_Click(null, null);
        }
    }
}
