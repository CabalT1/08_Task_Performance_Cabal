using EmployeeNamespace;

namespace WinFormsApp1
{
    public partial class conputeSalary_btn : Form
    {
        public conputeSalary_btn()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // Create employee object
                PartTimeEmployee emp = new PartTimeEmployee
                {
                    FirstName = firstname_txt.Text,
                    LastName = lastname_txt.Text,
                    Department = dept_txt.Text,
                    JobTitle = jobtitle_txt.Text,
                    RatePerHour = double.Parse(rph_txt.Text),
                    TotalHoursWorked = int.Parse(thw_txt.Text)
                };

                // Compute salary
                double salary = emp.ComputeSalary();

                // Show results in labels
                firstname_compute.Text = emp.FirstName;
                lastname_compute.Text = emp.LastName;
                salary_compute.Text = salary.ToString("N2");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
