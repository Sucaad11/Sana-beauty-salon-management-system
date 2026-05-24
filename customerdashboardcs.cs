using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;

namespace moole_event
{
    public partial class customerdashboardcs: Form
    {
        public customerdashboardcs()
        {
            InitializeComponent();
          
        }


        private void button2_Click(object sender, EventArgs e)
        {
           attendee at = new attendee();
         at.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Requesttdescription form2 = new Requesttdescription();
            form2.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
          customerdashboardcs form2 = new customerdashboardcs();
            form2.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            
            SqlConnection cn = new SqlConnection("data source=DESKTOP-LJUL734\\SQLEXPRESS;initial catalog=event;integrated security=true");

            SqlCommand cmd = new SqlCommand("INSERT INTO Events (EventTitle, EventDescription, EventType, EventDate) VALUES (@EventTitle, @EventDescription, @EventType, @EventDate)", cn);

            cmd.Parameters.AddWithValue("@id", txtid.Text);
            cmd.Parameters.AddWithValue("@EventTitle", txteventtitle.Text);
            cmd.Parameters.AddWithValue("@EventDescription", txteventds.Text);
            cmd.Parameters.AddWithValue("@EventType", txtcomboBox1.Text);
            cmd.Parameters.AddWithValue("@EventDate", DateTime.Parse(txteventdt.Text));

            cn.Open();
            cmd.ExecuteNonQuery();
            cn.Close();

            MessageBox.Show("Event created successfully!");
            dataProvider();
            button4.Enabled = false;

        }
        void dataProvider()
        {
            SqlConnection cn = new SqlConnection("data source=DESKTOP-LJUL734\\SQLEXPRESS;initial catalog=event;integrated security=true");
            SqlDataAdapter da = new SqlDataAdapter("select * from Events ", cn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }


        private void customerdashboardcs_Load(object sender, EventArgs e)
        {
            dataProvider();
            dataGridView1.SelectionChanged += dataGridView1_SelectionChanged;
        }
        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dataGridView1.SelectedRows[0];

                txtid.Text = row.Cells["id"].Value.ToString();
                txteventtitle.Text = row.Cells["EventTitle"].Value.ToString();
                txteventds.Text = row.Cells["EventDescription"].Value.ToString();
                txtcomboBox1.Text = row.Cells["EventType"].Value.ToString();
                txteventdt.Text = Convert.ToDateTime(row.Cells["EventDate"].Value).ToString("yyyy-MM-dd");
            }
        }


        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
           
        
            if (string.IsNullOrWhiteSpace(txtid.Text))
            {
                MessageBox.Show("Please enter Event ID to update.");
                return;
            }

            DateTime eventDate;
            if (!DateTime.TryParse(txteventdt.Text, out eventDate))
            {
                MessageBox.Show("Please enter a valid date in the Event Date field.");
                return;
            }

            try
            {
                SqlConnection cn = new SqlConnection("data source=DESKTOP-LJUL734\\SQLEXPRESS;initial catalog=event;integrated security=true");

                SqlCommand cmd = new SqlCommand("UPDATE Events SET EventTitle=@title, EventDescription=@desc, EventType=@type, EventDate=@date WHERE id=@id", cn);

                cmd.Parameters.AddWithValue("@id", txtid.Text);
                cmd.Parameters.AddWithValue("@title", txteventtitle.Text);
                cmd.Parameters.AddWithValue("@desc", txteventds.Text);
                cmd.Parameters.AddWithValue("@type", txtcomboBox1.Text);
                cmd.Parameters.AddWithValue("@date", eventDate);

                cn.Open();
                cmd.ExecuteNonQuery();
                cn.Close();

                MessageBox.Show("Event updated successfully!");
                dataProvider();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating event: " + ex.Message);
            }
        }

        


        

        private void button7_Click(object sender, EventArgs e)
        {

            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an event to delete.");
                return;
            }

            int eventId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["id"].Value);


            SqlConnection cn = new SqlConnection("data source=DESKTOP-LJUL734\\SQLEXPRESS;initial catalog=event;integrated security=true");
            SqlCommand cmd = new SqlCommand("DELETE FROM Events WHERE id = @id", cn);

            cmd.Parameters.AddWithValue("@id", eventId);

            cn.Open();
            cmd.ExecuteNonQuery();
            cn.Close();

            MessageBox.Show("Event deleted successfully!");
            dataProvider();
        }
    }
}
