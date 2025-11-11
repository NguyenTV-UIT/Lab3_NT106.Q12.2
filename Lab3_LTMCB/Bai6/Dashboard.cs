namespace Bai6
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        private void btn_server_Click(object sender, EventArgs e)
        {
            new Server().Show();
            btn_server.Enabled = false;
        }

        private void btn_client_Click(object sender, EventArgs e)
        {
            new Client().Show();
        }
    }
}
