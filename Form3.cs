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
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace moole_event
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
         customerdashboardcs form1 = new customerdashboardcs();
            form1.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            SqlConnection con = new SqlConnection(@"Data Source=.\SQLEXPRESS;Initial Catalog=event;Integrated Security=True");
            con.Open();
            string query = "INSERT INTO registration (ID, Name, Email, Password, UserType) VALUES (@ID, @Name, @Email, @Password, @UserType)";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@ID", textBox1.Text);
            cmd.Parameters.AddWithValue("@Name", txtname.Text);
            cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
            cmd.Parameters.AddWithValue("@Password", txtpassword.Text);

            string userType = "";
            if (radioCustomer.Checked)
                userType = "Customer";
            else if (radioAdmin.Checked)
                userType = "Administrator";

            cmd.Parameters.AddWithValue("@UserType", userType);

            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("data stored!");

            dataProvider();
            bool success = SaveCustomerToDatabase();
            if (success)
            {
                this.Hide();

                if (userType == "Customer")
                {
                    customerdashboardcs dashboard = new customerdashboardcs();
                    dashboard.Show();
                }
                else if (userType == "Administrator")
                {
                 Adminstrator adminForm = new Adminstrator(); 
                    adminForm.Show();
                }
            }

        }

        private bool SaveCustomerToDatabase()
        {
            try
            { 

                return true; 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
                return false;
            }


        }
        void dataProvider()
        {
            SqlConnection cn = new SqlConnection("data source=DESKTOP-LJUL734\\SQLEXPRESS;initial catalog=event;integrated security=true");
            SqlDataAdapter da = new SqlDataAdapter("select * from Registration ", cn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void Form3_Load(object sender, EventArgs e)
        {
            dataProvider();
            dataGridView1.SelectionChanged += dataGridView1_SelectionChanged;

        }

        private void button3_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Please enter ID to update.");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(@"Data Source=.\SQLEXPRESS;Initial Catalog=event;Integrated Security=True"))
                {
                    con.Open();
                    string query = @"UPDATE registration 
                             SET Name = @Name, Email = @Email, Password = @Password, UserType = @UserType 
                             WHERE ID = @ID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@ID", textBox1.Text);
                        cmd.Parameters.AddWithValue("@Name", txtname.Text);
                        cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                        cmd.Parameters.AddWithValue("@Password", txtpassword.Text);

                        string userType = "";
                        if (radioCustomer.Checked)
                            userType = "Customer";
                        else if (radioAdmin.Checked)
                            userType = "Administrator";

                        cmd.Parameters.AddWithValue("@UserType", userType);

                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                            MessageBox.Show("Record updated successfully!");
                        else
                            MessageBox.Show("Update failed. Please check the ID.");
                    }
                }
                dataProvider();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating record: " + ex.Message);
            }
        }

            private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dataGridView1.SelectedRows[0];
                textBox1.Text = row.Cells["ID"].Value.ToString();
                txtname.Text = row.Cells["Name"].Value.ToString();
                txtEmail.Text = row.Cells["Email"].Value.ToString();
                txtpassword.Text = row.Cells["Password"].Value.ToString();

                string userType = row.Cells["UserType"].Value.ToString();
                if (userType == "Customer")
                    radioCustomer.Checked = true;
                else if (userType == "Administrator")
                    radioAdmin.Checked = true;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Please enter ID to delete.");
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to delete this record?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection con = new SqlConnection(@"Data Source=.\SQLEXPRESS;Initial Catalog=event;Integrated Security=True"))
                    {
                        con.Open();
                        string query = "DELETE FROM registration WHERE ID = @ID";
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@ID", textBox1.Text);
                            int rows = cmd.ExecuteNonQuery();

                            if (rows > 0)
                            {
                                MessageBox.Show("Record deleted successfully!");
                                
                                dataProvider(); 
                            }
                            else
                            {
                                MessageBox.Show("Delete failed. ID not found.");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting record: " + ex.Message);
                }
            }
        }

        private void radioAdmin_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}


