using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace moole_event
{
    public partial class attendee : Form
    {
        public attendee()
        {
            InitializeComponent();
        }

        private void attendee_Load(object sender, EventArgs e)
        {
            dataProvider();
        }

        void dataProvider()
        {
            try
            {
                string connectionString = "data source=DESKTOP-LJUL734\\SQLEXPRESS;initial catalog=event;integrated security=true";
                using (SqlConnection cn = new SqlConnection(connectionString))
                {
                    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Attendees", cn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtattendee.Text))
                {
                    MessageBox.Show("Please enter attendee name.");
                    return;
                }

                string connectionString = "data source=DESKTOP-LJUL734\\SQLEXPRESS;initial catalog=event;integrated security=true";
                using (SqlConnection cn = new SqlConnection(connectionString))
                {
                    cn.Open();
                    SqlCommand cmd = new SqlCommand("INSERT INTO Attendees (AttendeeName) VALUES (@name)", cn);
                    cmd.Parameters.AddWithValue("@name", txtattendee.Text);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Attendee added successfully!");
                txtattendee.Clear(); 
                dataProvider(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving attendee: " + ex.Message);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            customerdashboardcs form1 = new customerdashboardcs();
            form1.Show();
            this.Hide();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           
        }
    }
}
