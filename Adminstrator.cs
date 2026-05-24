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

namespace moole_event
{
    public partial class Adminstrator: Form
    {
        public Adminstrator()
        {
            InitializeComponent();
        }

        private void Adminstrator_Load(object sender, EventArgs e)
        {
            dataProvider();
        }
        private void dataProvider()
        {
            string conStr = "data source=DESKTOP-LJUL734\\SQLEXPRESS;initial catalog=event;integrated security=true";
            using (SqlConnection cn = new SqlConnection(conStr))
            {
                cn.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Events", cn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            dataProvider();
        }

        private void button3_Click(object sender, EventArgs e) {
            try
            {
                if (dataGridView1.CurrentRow == null || dataGridView1.CurrentRow.Index < 0)
                {
                    MessageBox.Show("Fadlan dooro row sax ah.");
                    return;
                }

                int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Id"].Value);

                using (SqlConnection cn = new SqlConnection("data source=DESKTOP-LJUL734\\SQLEXPRESS;initial catalog=event;integrated security=true"))
                {
                    cn.Open();

                    
                    SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM Actions WHERE Id = @Id", cn);
                    checkCmd.Parameters.AddWithValue("@Id", id);
                    int count = (int)checkCmd.ExecuteScalar();

                    if (count == 0)
                    {
                        MessageBox.Show("ID-kan lama helin database-ka.");
                        return;
                    }

                 
                    SqlCommand cmd = new SqlCommand("UPDATE Actions SET Status = 'Deleted' WHERE Id = @Id", cn);
                    cmd.Parameters.AddWithValue("@Id", id);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Xogtii si guul leh ayaa loo delete gareeyay!");
                    }
                    else
                    {
                        MessageBox.Show("Delete-ku wuu fashilmay.");
                    }
                }

               
                dataProvider();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Khalad dhacay: " + ex.Message);
            }

            MessageBox.Show(string.Join(", ", dataGridView1.Columns.Cast<DataGridViewColumn>().Select(c => c.Name)));

        }


 private void button1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Id"].Value);

                SqlConnection cn = new SqlConnection("data source=DESKTOP-LJUL734\\SQLEXPRESS;initial catalog=event;integrated security=true");
                cn.Open();

                SqlCommand cmd = new SqlCommand("UPDATE Actions SET Status = 'Approved' WHERE Id = @Id", cn);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();

                cn.Close();
                MessageBox.Show("Approved successfully!");
                dataProvider();
            }
        }
    }
}
