using Lab3_LTMCB;

namespace Bai4
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        private void btn_client_Click(object sender, EventArgs e)
        {
            new CinemaClient().Show();
        }

        private void btn_server_Click(object sender, EventArgs e)
        {
            new CinemaServer().Show();
        }
    }
}
