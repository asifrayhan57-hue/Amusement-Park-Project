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
    public partial class picnic : Form
    {
        SqlConnection con = new SqlConnection("Data Source=DESKTOP-UH7FI92\\SQLEXPRESS; Initial Catalog=cartt; User Id=sa; Password=21454803");
        public picnic()
        {
            InitializeComponent();
        }

        private void picnic_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("INSERT INTO Reservations (ReservationDate, StartTime, EndTime, NumberOfGuests, Name, Email, PhoneNumber) VALUES (@ReservationDate, @StartTime, @EndTime, @NumberOfGuests, @Name, @Email, @PhoneNumber)", con);
                cmd.Parameters.AddWithValue("@ReservationDate", datePicker.Value.Date);
                cmd.Parameters.AddWithValue("@StartTime", startTimePicker.Value.TimeOfDay);
                cmd.Parameters.AddWithValue("@EndTime", endTimePicker.Value.TimeOfDay);
                cmd.Parameters.AddWithValue("@NumberOfGuests", Convert.ToInt32(numGuestsUpDown.Value));
                cmd.Parameters.AddWithValue("@Name", nameTextBox.Text);
                cmd.Parameters.AddWithValue("@Email", emailTextBox.Text);
                cmd.Parameters.AddWithValue("@PhoneNumber", phoneTextBox.Text);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Reservation submitted successfully!");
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

        private void EXIT_Click(object sender, EventArgs e)
        {
           picnic_submit picnic_Submit = new picnic_submit();
            picnic_Submit.Show();
            this.Close();

        }
    }
}
