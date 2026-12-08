using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Label1_Click(object sender, EventArgs e)
        {

        }

        private void Label2_Click(object sender, EventArgs e)
        {

        }

        private void Label3_Click(object sender, EventArgs e)
        {

        }

        private void ButterAmount_Click(object sender, EventArgs e)
        {

        }

        private void Label8_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void CalculateButton_Click(object sender, EventArgs e)
        {
            int.TryParse(CookieNumber.Text, out int NumberOfCookies);
            if (NumberOfCookies <= 0)
            {
                MessageBox.Show("Please enter a postitive whole nubmer of cookies");
                return;

            }
            double originalCookies = 48;
            double originalButter = 1.0;
            double originalSugar = 1.5;
            double originalFlour = 2.75;

            double sugarNeeded = (originalSugar / originalCookies) * NumberOfCookies;
            double butterNeeded = (originalButter / originalCookies) * NumberOfCookies;
            double flourNeeded = (originalFlour / originalCookies) * NumberOfCookies;

            SugarAmount.Text = sugarNeeded.ToString("F2") + "cups";
            ButterAmount.Text = butterNeeded.ToString("F2") + "cups";
            FlourAmount.Text = flourNeeded.ToString("F2") + "cups";
        }

        private void CookieNumber_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
