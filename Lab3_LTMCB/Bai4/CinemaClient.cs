using Microsoft.VisualBasic.Devices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Lab3_LTMCB.CinemaClient;

namespace Lab3_LTMCB
{
    public partial class CinemaClient : Form
    {
        private List<Order> orders = new List<Order>();
        private Dictionary<string, List<string>> soldTickets = new Dictionary<string, List<string>>();
        private int currentOrderIndex = -1;
        private NetworkStream ns;
        private TcpClient tcpClient;
        private Byte[] bytes;
        private IPAddress ipAddress;
        private StreamReader reader;
        private StreamWriter writer;

        public CinemaClient()
        {
            InitializeComponent();
            cbb_movie.Items.AddRange(movieList.Select(a => a.Name).ToArray());
            var allRooms = movieList.SelectMany(a => a.Rooms).Distinct().OrderBy(r => r).Select(i => (object)i).ToArray();
            cbb_room.Items.AddRange(allRooms);
            cbb_room.SelectedIndex = -1;
            cbb_room.SelectedIndex = -1;

            btn_sdtsv.Enabled = false;
        }

        protected List<Movie> movieList = new List<Movie>()
        {
            new Movie { Name = "Đào, phở và piano" , Price = 45000, Rooms = {1,2,3 } },
            new Movie { Name = "Mai" , Price = 100000, Rooms = {2,3 } },
            new Movie { Name = "Gặp lại chị bầu" , Price = 70000, Rooms = {1 } },
            new Movie { Name = "Tarot" , Price = 90000, Rooms = {3} }
        };
        private void Client_Load(object sender, EventArgs e)
        {

        }

        public class Movie
        {
            public string Name { get; set; }
            public int Price { get; set; }
            public List<int> Rooms { get; set; } = new List<int>();
            public int RequestedTickets { get; set; }
            public int SoldTickets { get; set; } = 0;
            public int TotalSeats => Rooms.Count * 15;
        }

        public class Order
        {
            public string CustomerName { get; set; }
            public string MovieName { get; set; }
            public string RoomNumber { get; set; }
            public int TicketCount { get; set; }
            public List<string> Seats { get; set; } = new List<string>();
            public int TotalPrice { get; set; }
        }


        private void btn_svcnt_Click(object sender, EventArgs e)
        {
            tcpClient = new TcpClient();
            ipAddress = IPAddress.Parse("127.0.0.1");
            IPEndPoint iPEndPoint = new IPEndPoint(ipAddress, 8080);
            try
            {
                tcpClient.Connect(iPEndPoint);
                ns = tcpClient.GetStream();
                btn_svcnt.Enabled = false;
                btn_svdiscnt.Enabled = true;
                btn_sdtsv.Enabled = true;
                var stream = tcpClient.GetStream();
                reader = new StreamReader(stream, Encoding.UTF8);
                writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private bool IsValidSeat(string seat)
        {
            string[] validSeats = { "A1", "A2", "A3", "A4", "A5", "B1", "B2", "B3", "B4", "B5", "C1", "C2", "C3", "C4", "C5" };
            return validSeats.Contains(seat);
        }

        private int GetDefaultPrice(string movieName)
        {

            Dictionary<string, int> defaultPrices = new Dictionary<string, int>
            {
                { "Đào, phở và piano", 45000 },
                { "Mai", 100000 },
                { "Gặp lại chị bầu", 70000 },
                { "Tarot", 90000 }
            };
            return defaultPrices[movieName];
        }

        private int CalculateTotalPrice(Movie movie, List<string> seats)
        {
            int totalPrice = 0;
            foreach (string seat in seats)
            {
                int seatPrice = movie.Price;
                switch (seat)
                {
                    case "B2":
                    case "B3":
                    case "B4":
                        seatPrice *= 2;
                        break;
                    case "A1":
                    case "A5":
                    case "C1":
                    case "C5":
                        seatPrice /= 4;
                        break;
                }
                totalPrice += seatPrice;
            }
            return totalPrice;
        }

        private void DisplayOrder(int index)
        {
            if (index < 0 || index >= orders.Count) return;

            Order order = orders[index];
            tb_name.Text = order.CustomerName;
            cbb_movie.Text = order.MovieName;
            cbb_room.Text = order.RoomNumber;

            foreach (Control control in this.Controls)
            {
                if (control is CheckBox cb && cb.Name.StartsWith("cb_"))
                {
                    cb.Checked = false;
                }
            }

            foreach (string seat in order.Seats)
            {
                string cbName = "cb_" + seat;
                Control[] controls = this.Controls.Find(cbName, true);
                if (controls.Length > 0 && controls[0] is CheckBox cb)
                {
                    cb.Checked = true;
                }
            }

        }


        private int CalculateSeatPrice(Movie movie, string seat)
        {
            int seatPrice = movie.Price;
            switch (seat)
            {
                case "B2":
                case "B3":
                case "B4":
                    seatPrice *= 2;
                    break;
                case "A1":
                case "A5":
                case "C1":
                case "C5":
                    seatPrice /= 4;
                    break;
            }
            return seatPrice;
        }

        private void btn_sdtsv_Click(object sender, EventArgs e)
        {
            if (tcpClient == null || !tcpClient.Connected)
            {
                MessageBox.Show("Vui lòng kết nối đến server trước.", "Chưa kết nối", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string movieName = cbb_movie.SelectedItem.ToString();
            string roomNumber = cbb_room.SelectedItem.ToString();
            string customerName = tb_name.Text.Trim();
            List<string> selectedSeats = new List<string>();
            foreach (Control control in this.Controls)
            {
                if (control is CheckBox cb && cb.Checked && cb.Name.StartsWith("cb_"))
                {
                    selectedSeats.Add(cb.Name.Substring(3));
                }
            }
            if (string.IsNullOrWhiteSpace(customerName) || selectedSeats.Count == 0)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin và chọn ghế.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string seatsString = string.Join(",", selectedSeats);
            string message = $"BOOK|{movieName}|{roomNumber}|{customerName}|{seatsString}";

            try
            {

                writer.WriteLine(message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gửi dữ liệu thất bại: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Disconnect();
            }
        }
        private void Disconnect()
        {
            if (tcpClient != null)
            {
                reader?.Close();
                writer?.Close();
                tcpClient.Close();
                tcpClient = null;

                MessageBox.Show("Đã ngắt kết nối khỏi server.");
            }

            btn_svcnt.Enabled = true;
            btn_sdtsv.Enabled = false;
        }

        private void btn_svdiscnt_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
