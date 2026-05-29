using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace PROJECT
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Nametextbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void hoursworkedtextBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void NumberDeptextBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void Calculatebutton1_Click(object sender, EventArgs e)
        {
            // Variables
            double hoursWorked;
            int dependents;

            

            // Validate Hours Worked
            if (!double.TryParse(hoursworkedtextBox2.Text, out hoursWorked))
            {
                MessageBox.Show("Please enter valid hours worked.");
                return;
            }

            // Validate Dependents
            if (!int.TryParse(NumberDeptextBox3.Text, out dependents))
            {
                MessageBox.Show("Please enter valid number of dependents.");
                return;
            }

            // Calculations
            PayrollCalculator calc = new PayrollCalculator();

            double grossPay = calc.CalculateGrossPay(hoursWorked);

            double uifDeduction = calc.CalculateUIF(grossPay);

            double payeDeduction =
                calc.CalculatePAYE(grossPay, dependents);

            double membershipFee =
                calc.CalculateMembership(grossPay);

            double totalDeductions =
                calc.CalculateTotalDeductions(
                    uifDeduction,
                    payeDeduction,
                    membershipFee);

            double netPay =
                calc.CalculateNetPay(
                    grossPay,
                    totalDeductions);

            // Display Results
            CrossPaytextBox1.Text = grossPay.ToString("C");

            UIFdeductiontextBox3.Text = uifDeduction.ToString("C");

            NetPaytextBox.Text = payeDeduction.ToString("C");

            MembershiptextBox4.Text = membershipFee.ToString("C");

            TotalDeduction.Text = totalDeductions.ToString("C");

            NetPaytextBox.Text = netPay.ToString("C");
            PayeDeduction.Text = payeDeduction.ToString("C");

        }

        private void Reset_Click(object sender, EventArgs e)
        {
            // Clear Inputs
            Nametextbox.Clear();
            hoursworkedtextBox2.Clear();
            NumberDeptextBox3.Clear();
            PayeDeduction.Clear();
            // Clear Outputs
            CrossPaytextBox1.Clear();
            UIFdeductiontextBox3.Clear();
            NetPaytextBox.Clear();
            MembershiptextBox4.Clear();
            TotalDeduction.Clear();
            PayeDeduction.Clear();
            // Focus back to name textbox
            Nametextbox.Focus();
        }

        private void Exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void CrossPaytextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void UIFdeductiontextBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void MembershiptextBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void TotalDeduction_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void PayeDeduction_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
