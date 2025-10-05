using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace AmusementParkProject
{
    public partial class checkout : Form
    {
        public static checkout instance;
       
        public checkout()
        {
            InitializeComponent();
            instance = this;
        }
        SqlConnection con = new SqlConnection("Data Source=DESKTOP-UH7FI92\\SQLEXPRESS; Initial Catalog=cartt; User Id=sa; Password=21454803");
       
        private void label2_Click(object sender, EventArgs e)
        {

        }

        

        private void button1_Click(object sender, EventArgs e)
        {
            string username = "";
            String c_username, c_password;
            c_username = check_username.Text;
            c_password = check_password.Text;
            try
            {
                String query = "SELECT * FROM checkout_table WHERE c_username = @username AND c_password = @password";
                SqlDataAdapter sda = new SqlDataAdapter(query, con);

                // Adding parameters to the SqlCommand object
                sda.SelectCommand.Parameters.AddWithValue("@username", check_username.Text);
                sda.SelectCommand.Parameters.AddWithValue("@password", check_password.Text);

                DataTable dt = new DataTable();
                sda.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    username = check_username.Text;
                    // Authentication successful
                    ticket ticketForm = new ticket(username);
                    ticketForm.Show();
                    this.Hide();
                }
                else
                {
                    // Authentication failed
                    MessageBox.Show("Invalid login details");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }
            finally
            {
                con.Close();
            }

        }
        // Assuming you have a LoginForm with a method to handle successful login
        private void LoginSuccess(string username)
        {
            // Open the ticket form and pass the username
            ticket ticketForm = new ticket(username);
            ticketForm.Show();
            this.Hide(); // Optionally hide the login form
        }

        private void checkout_Load(object sender, EventArgs e)
        {

        }

        private void progressBar2_Click(object sender, EventArgs e)
        {

        }

       

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            newcustomer newcus = new newcustomer();
            newcus.Show();
            this.Hide();
        }
    }
}
