using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace AmusementParkProject
{
    public partial class ticket : Form
    {
        SqlConnection con = new SqlConnection("Data Source=DESKTOP-UH7FI92\\SQLEXPRESS; Initial Catalog=cartt; User Id=sa; Password=21454803");
        SqlCommand cmd;
        SqlDataAdapter adapter;
        private DataTable customerDataTable;
        DataTable ridesDataTable;
        string username; // Field to store the username

        // Modify the constructor to accept the username
       

        public ticket(string username)
        {
            InitializeComponent();
                this.username = username;
            usernameLabel.Text = "Welcome, " + username;
            PopulateRidesData();
        }



       

        // Method to populate rides DataGridView with data from SQL database
        private void PopulateRidesData()
        {
            try
            {
                // Open connection
                con.Open();

                // Define SQL query to select all data from table_1
                string query = "SELECT * FROM table_1";

                // Initialize SqlCommand with the query and connection
                cmd = new SqlCommand(query, con);

                // Initialize SqlDataAdapter
                adapter = new SqlDataAdapter(cmd);

                // Initialize DataTable
                ridesDataTable = new DataTable();

                // Fill the DataTable with data from the database
                adapter.Fill(ridesDataTable);

                // Bind the DataTable to the rides DataGridView
                rides.DataSource = ridesDataTable;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                // Close connection
                con.Close();
            }
        }

        private void Place_order_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Order placed. What do you want to do next? Click Yes to exit. Click No to return to the rides page.", "Order Placed", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            // Check the user's choice
            if (result == DialogResult.Yes)
            {
                // Empty Table_1 in the database
                EmptyTable1();

                // Close the current form
                this.Close();
            }
            else if (result == DialogResult.No)
            {
                // Navigate back to the "rides" form or any other form
                // Assuming "ridesForm" is the name of the form you want to navigate back to
                Form1 frmRides = new Form1();
                frmRides.Show();

                // Close the current form if needed
                // this.Close();
            }
        }

        // Method to empty Table_1 in the database
        private void EmptyTable1()
        {
            try
            {
                con.Open();
                string query = "DELETE FROM table_1";
                cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }


        private void ticket_Load(object sender, EventArgs e)
        {
            // No need to re-initialize the connection here; already done at field level.
        }

       

        private void rides_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Handle cell content click event if needed
        }

        private void button1_Click(object sender, EventArgs e) { }
private void button2_Click(object sender, EventArgs e) { }
private void button3_Click(object sender, EventArgs e) { }
private void button4_Click(object sender, EventArgs e) { }
private void button5_Click(object sender, EventArgs e) { }
private void button6_Click(object sender, EventArgs e) { }
private void button8_Click(object sender, EventArgs e) { }
private void button10_Click(object sender, EventArgs e) { }
private void button11_Click(object sender, EventArgs e) { }
private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
private void Form1_Load(object sender, EventArgs e) { }
    }
}
    

   

