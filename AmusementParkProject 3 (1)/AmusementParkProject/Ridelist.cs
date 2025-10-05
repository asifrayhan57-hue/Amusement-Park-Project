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

namespace AmusementParkProject
{
    public partial class Ridelist : Form
    {
        public Ridelist()
        {
            InitializeComponent();
        }
        readonly SqlConnection con = new SqlConnection("Data Source=DESKTOP-UH7FI92\\SQLEXPRESS; Initial Catalog=cartt; User Id=sa; Password=21454803");
        
        private void button4_Click(object sender, EventArgs e)
        {
            disp_data();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(textBox1.Text) && !string.IsNullOrEmpty(textBox2.Text) && !string.IsNullOrEmpty(textBox3.Text) && !string.IsNullOrEmpty(textBox4.Text))
                {
                    con.Open();
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "INSERT INTO Table_2 ([Ride Name], [Ride id], Price, Available) VALUES (@Value1, @Value2, @Value3, @Value4)";
                    cmd.Parameters.AddWithValue("@Value1", textBox1.Text);
                    cmd.Parameters.AddWithValue("@Value2", textBox2.Text);
                    cmd.Parameters.AddWithValue("@Value3", textBox3.Text);
                    cmd.Parameters.AddWithValue("@Value4", textBox4.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Record added successfully");
                }
                else
                {
                    MessageBox.Show("One or more text boxes are empty.");
                }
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

        public void disp_data()
        {

            try
            {
                con.Open();
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "select * from Table_2";
                cmd.ExecuteNonQuery();
                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);

                // Assuming dataGridView2 is the name of your DataGridView
                dataGridView2.DataSource = dt;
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

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Ridelist_Load(object sender, EventArgs e)
        {
            disp_data();
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                // Check if any row is selected
                if (dataGridView2.SelectedRows.Count > 0)
                {
                    // Enable editing for the selected row
                    dataGridView2.ReadOnly = false;
                    dataGridView2.EditMode = DataGridViewEditMode.EditProgrammatically;
                    dataGridView2.BeginEdit(true);
                }
                else
                {
                    MessageBox.Show("Please select a row to update");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // You can handle the CellEndEdit event to perform the update when editing is complete
        private void dataGridView2_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                // Get the updated values from the edited row
                DataGridViewRow updatedRow = dataGridView2.Rows[e.RowIndex];
                string updatedRideName = updatedRow.Cells["Ride Name"].Value.ToString();
                string updatedRideId = updatedRow.Cells["Ride id"].Value.ToString();
                string updatedPrice = updatedRow.Cells["Price"].Value.ToString();
                string updatedAvailable = updatedRow.Cells["Available"].Value.ToString(); // Replace "Available" with the actual name of the column

                // Open the connection
                con.Open();

                // Execute the update command
                SqlCommand cmd = new SqlCommand("UPDATE Table_2 SET [Ride Name] = @RideName, [Ride id] = @RideId, Price = @Price, Available = @Available WHERE [Ride id] = @RideId", con);
                cmd.Parameters.AddWithValue("@RideName", updatedRideName);
                cmd.Parameters.AddWithValue("@RideId", updatedRideId);
                cmd.Parameters.AddWithValue("@Price", updatedPrice);
                cmd.Parameters.AddWithValue("@Available", updatedAvailable);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Record updated successfully");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                // Close the connection
                con.Close();
            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                // Check if any row is selected
                if (dataGridView2.SelectedRows.Count > 0)
                {
                    // Prompt the user for confirmation before deleting
                    DialogResult result = MessageBox.Show("Are you sure you want to delete this record?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.Yes)
                    {
                        // Open the connection
                        con.Open();

                        // Loop through each selected row and delete it from the database
                        foreach (DataGridViewRow row in dataGridView2.SelectedRows)
                        {
                            // Get the ID of the row to be deleted
                            int rideId = Convert.ToInt32(row.Cells["Ride id"].Value); // Replace "Ride id" with the actual name of the column containing the ID

                            // Execute the delete command
                            SqlCommand cmd = new SqlCommand("DELETE FROM Table_2 WHERE [Ride id] = @RideId", con);
                            cmd.Parameters.AddWithValue("@RideId", rideId);
                            cmd.ExecuteNonQuery();

                            // Remove the row from the DataGridView
                            dataGridView2.Rows.Remove(row);
                        }

                        MessageBox.Show("Record(s) deleted successfully");
                    }
                }
                else
                {
                    MessageBox.Show("Please select a row to delete");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                // Close the connection
                con.Close();
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            Home home = new Home();
            home.Show();
            this.Close();
        }
    }
}
