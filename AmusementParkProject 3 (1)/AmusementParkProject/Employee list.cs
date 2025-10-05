using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AmusementParkProject
{
    public partial class Employee_list : Form
    {
        public Employee_list()
        {
            InitializeComponent();
            DisplayEmp();
        }
        readonly SqlConnection Con = new SqlConnection(connectionString: @"Data Source=DESKTOP-UH7FI92\SQLEXPRESS; Initial Catalog=cartt; User Id=sa; Password=21454803");
        private void DisplayEmp()
        {
            try 
            {
                Con.Open();
                string Query = "select * from ETBL";
                SqlDataAdapter sda = new SqlDataAdapter(Query, Con);
                SqlCommandBuilder builder = new SqlCommandBuilder(sda);
                var ds = new DataSet();
                sda.Fill(ds);
                dataGridView1.DataSource = ds.Tables[0];
                Con.Close();
            }catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                Con.Close();
            }
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void CrossBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void HomeBtn_Click(object sender, EventArgs e)
        {
            Home h = new Home();
            h.Show();
            this.Hide();
        }

        private void AddBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (textBox1.Text == "" || textBox2.Text == "" || textBox3.Text == "" || textBox4.Text == "")
                {
                    MessageBox.Show("Missing Information");
                }
                else
                {
                    Con.Open();
                    // Format the date value to yyyy-MM-dd format
                    string dob = dateTimePicker1.Value.Date.ToString("yyyy-MM-dd");

                    // Construct the SQL query with parameters to avoid SQL injection
                    string query = "INSERT INTO ETBL (EmpId, EmpName, EmpAdd, EmpPos, EmpDob, EmpPhone, EmpGen, EmpEdu) VALUES (@EmpId, @EmpName, @EmpAdd, @EmpPos, @EmpDob, @EmpPhone, @EmpGen, @EmpEdu)";
                    SqlCommand cmd = new SqlCommand(query, Con);

                    // Add parameters to the SQL command
                    cmd.Parameters.AddWithValue("@EmpId", textBox1.Text);
                    cmd.Parameters.AddWithValue("@EmpName", textBox2.Text);
                    cmd.Parameters.AddWithValue("@EmpAdd", textBox3.Text);
                    cmd.Parameters.AddWithValue("@EmpPos", comboBox2.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@EmpDob", dob); // Use the formatted date value
                    cmd.Parameters.AddWithValue("@EmpPhone", textBox4.Text);
                    cmd.Parameters.AddWithValue("@EmpGen", comboBox1.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@EmpEdu", comboBox4.SelectedItem.ToString());

                    // Execute the SQL command
                    cmd.ExecuteNonQuery();
                    Con.Close();
                    MessageBox.Show("Record Entered Successfully");
                    DisplayEmp();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                Con.Close();
            }

        }

        private void Employee_list_Load(object sender, EventArgs e)
        {
            DisplayEmp();
        }

        private void DelBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (textBox1.Text == "")
                {
                    MessageBox.Show("Enter the Employee Id");
                }
                else
                {
                    Con.Open();
                    string query = "delete from ETBL WHERE EmpId='" + textBox1.Text + "';";
                    SqlCommand cmd = new SqlCommand(query, Con);
                    cmd.ExecuteNonQuery();
                    Con.Close();
                    MessageBox.Show("Record Deleted Successfully");
                    DisplayEmp();

                }
                
            }catch(Exception ex) 
            {
                MessageBox.Show(ex.Message);
            }
           finally 
            {
                Con.Close();
            }
        }

        private void ResetBtn_Click(object sender, EventArgs e)
        {
            textBox1.Text = " ";
            textBox2.Text = " ";
            comboBox1.Text = " ";
            textBox3.Text = " ";
            comboBox2.Text = " ";
            textBox4.Text = " ";
            comboBox4.Text = " ";

        }

       // private void UpdateBtn_Click(object sender, EventArgs e)
       // {
        //    try
         //  {
           //     if (textBox1.Text == " " || textBox2.Text == " " || textBox3.Text == "" || textBox4.Text == "")
            //    {
             //       MessageBox.Show("Missing Information");

             //  }
              //  else
              // {
               //     Con.Open();
                //    String query = "update  ETBL set EmpId='" + textBox1.Text + "',EmpName= '" + textBox2.Text + "',EmpAdd='" + textBox3.Text + "',EmpPos='" + comboBox2.SelectedItem.ToString() + "',EmpDob='" + dateTimePicker1.Value.Date + "',EmpPhone='" + textBox4.Text + "',EmpGen='" + comboBox1.SelectedItem.ToString() + "',EmpEdu='" + comboBox4.SelectedItem.ToString() + "';";
                 //   SqlCommand cmd = new SqlCommand(query, Con);
                 //   cmd.ExecuteNonQuery();
                 //   Con.Close();
                  //  MessageBox.Show("Record Updated Successfully");
                  //  DisplayEmp();
                //}

          //  }
           // catch(Exception ex)
           // {
             //   MessageBox.Show(ex.Message);
           // }
           // finally
            //{
            //    Con.Close();
           // }
      //  }

        private void dataGridView1_DoubleClick(object sender, EventArgs e)
        {
            textBox1.Text = dataGridView1.SelectedRows[0].Cells[0].Value.ToString();
            textBox2.Text = dataGridView1.SelectedRows[0].Cells[1].Value.ToString();
            textBox3.Text = dataGridView1.SelectedRows[0].Cells[2].Value.ToString();
            comboBox2.Text = dataGridView1.SelectedRows[0].Cells[3].Value.ToString();
            textBox4.Text = dataGridView1.SelectedRows[0].Cells[5].Value.ToString();
            comboBox1.Text = dataGridView1.SelectedRows[0].Cells[6].Value.ToString();
            comboBox4.Text = dataGridView1.SelectedRows[0].Cells[7].Value.ToString();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        //private void UpdateBtn_Click(object sender, EventArgs e)
        //{
        //   Con.Open();
        // string query = "UPDATE ETBL SET EmpName =@EmpName,EmpAdd=@EmpAdd,EmpPos=@EmpPos,EmpDob=@EmpDob,EmpPhone=@EmpPhone,EmpGen=@EmpGen,Emp=@EmpEdu WHERE EmpId=@EmpId";
        // string query = "UPDATE ETBL SET EmpName = @EmpName, EmpAdd = @EmpAdd, EmpPos = @EmpPos, EmpDob = @EmpDob, EmpPhone = @EmpPhone, EmpGen = @EmpGen, EmpEdu = @EmpEdu WHERE EmpId = @EmpId";

        //SqlCommand cmd = new SqlCommand(query, Con);

        // cmd.Parameters.AddWithValue("@EmpName", textBox2.Text);
        // cmd.Parameters.AddWithValue("@EmpAdd", textBox3.Text);
        //cmd.Parameters.AddWithValue("@EmpPos", comboBox2.Text);
        //cmd.Parameters.AddWithValue("@EmpDob", dateTimePicker1.Value.Date);
        //cmd.Parameters.AddWithValue("@EmpPhone", textBox4.Text);
        //cmd.Parameters.AddWithValue("@EmpGen", comboBox1.Text);
        //cmd.Parameters.AddWithValue("@EmpEdu", comboBox4.Text);
        //cmd.Parameters.AddWithValue("@EmpId", textBox1.Text);

        //cmd.ExecuteNonQuery();
        //Con.Close();
        //MessageBox.Show("Record Update Successfully");
        //DisplayEmp();

        // }
    }
}
