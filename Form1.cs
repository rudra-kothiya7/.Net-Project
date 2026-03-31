namespace HOTEL_M
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void guna2CirclePictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if(txtUsername.Text == "Rudra" && txtPassword.Text == "Rudra")
            {
                labelError.Visible=false;
                Dashboard ds= new Dashboard();
                this.Hide();
                ds.Show();
            }
            else
            {
                labelError.Visible=true;
                txtPassword.Clear();
            }
        }
    }
}
