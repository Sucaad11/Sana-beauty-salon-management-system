using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace moole_event
{
    public partial class Requesttdescription : Form
    {
        public Requesttdescription()
        {
            InitializeComponent();
        }

       
        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtreq.Text))
            {
                MessageBox.Show("Please enter a request description.");
                return;
            }

            string connectionString = "data source=DESKTOP-LJUL734\\SQLEXPRESS;initial catalog=event;integrated security=true";
            using (SqlConnection cn = new SqlConnection(connectionString))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("INSERT INTO Requests (RequestText) VALUES (@request)", cn);
                cmd.Parameters.AddWithValue("@request", txtreq.Text);
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Request submitted successfully!");
            txtreq.Clear(); 
            dataProvider();  
        }

        
        private void button2_Click(object sender, EventArgs e)
        {
            customerdashboardcs form1 = new customerdashboardcs();
            form1.Show();
            this.Hide();
        }

        
        void dataProvider()
        {
            string connectionString = "data source=DESKTOP-LJUL734\\SQLEXPRESS;initial catalog=event;integrated security=true";
            using (SqlConnection cn = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Requests", cn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

       
        private void Requesttdescription_Load(object sender, EventArgs e)
        {
            dataProvider();
        }
    }
}
