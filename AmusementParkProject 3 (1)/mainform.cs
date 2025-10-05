using System.Windows.Forms;
using System;

namespace AmusementParkProject
{
    public partial class mainform : Form
    {
        public mainform()
        {
            InitializeComponent();
           
        }

        private void RIDES_Click(object sender, EventArgs e)
        {
            // Create an instance of the rides form
            Form1 rides = new Form1();

            // Show the rides form
            rides.Show();
        }

       

        private void EMPLOYEE_Click(object sender, EventArgs e)
        {
            employee employee = new employee();
            employee.Show();
        }

        private void picnic_Click(object sender, EventArgs e)
        {
            picnic picnic = new picnic();
            picnic.Show();
        }

        private void mainform_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        
    }
}
