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

namespace AmusementParkProject
{
    public partial class newcustomer : Form
    {

        public newcustomer()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection("Data Source=DESKTOP-UH7FI92\\SQLEXPRESS; Initial Catalog=cartt; User Id=sa; Password=21454803");

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // Open a connection to the database
                using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-UH7FI92\\SQLEXPRESS; Initial Catalog=cartt; User Id=sa; Password=21454803"))
                {
                    con.Open();

                    // Define the SQL query to insert data into the checkout_table
                    string query = "INSERT INTO checkout_table (c_username, c_password) VALUES (@username, @password)";

                    // Create a SqlCommand object with the query and connection
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        // Add parameters to the query to prevent SQL injection
                        cmd.Parameters.AddWithValue("@username", c_user.Text);
                        cmd.Parameters.AddWithValue("@password", c_pass.Text);

                        // Execute the query
                        int rowsAffected = cmd.ExecuteNonQuery();

                        // Check if the query executed successfully
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("User registered successfully!");
                        }
                        else
                        {
                            MessageBox.Show("Failed to register user.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }



            checkout form = new checkout();
            form.FormClosed += (s, args) => this.Show();
            this.Hide();
            form.Show();
        }
    }

       
    }

